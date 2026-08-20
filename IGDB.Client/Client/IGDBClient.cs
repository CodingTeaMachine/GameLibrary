using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using DotNetEnv;
using IGDB.Client.Attributes;
using IGDB.Client.Models;
using IGDB.Client.Models.Helpers;
using IGDB.Client.TokenManager;
using Microsoft.Extensions.Logging;

namespace IGDB.Client.Client;

public sealed class IgdbClient(ITokenManager tokenManager, ILogger<IgdbClient> logger) : IIgdbClient, IDisposable
{
	private const string
		IgdbEndpoint = "https://api.igdb.com/v4/"; // TODO: Move into a config file instead of a constant string

	private const string
		IgdbImageEndpoint =
			"https://images.igdb.com/igdb/image/upload/"; // TODO: Move into a config file instead of a constant string

	private readonly HttpClient _httpClient = new();
	private readonly HttpClient _imageHttpClient = GetImageClient();

	// IGDB's documented concurrent query limit (not requests — a multiquery batch counts each sub-query).
	private const int MaxConcurrentQueries = 10;

	private static readonly SemaphoreSlim ConcurrencyGate =
		new(initialCount: MaxConcurrentQueries, maxCount: MaxConcurrentQueries);

	private static readonly SemaphoreSlim RatePacingLock = new(1, 1);
	private static DateTimeOffset _lastRequestTime = DateTimeOffset.MinValue;
	private static readonly TimeSpan MinRequestInterval = TimeSpan.FromMilliseconds(250); // 4 req/s
	private static readonly TimeSpan ConcurrencyGateTimeout = TimeSpan.FromSeconds(30);


	public async Task<IEnumerable<TEntity>> QueryAsync<TEntity>(IIgdbQueryBuilder query) where TEntity : BaseIgdbEntity
	{
		var client = await GetClientAsync();
		var endpoint = GetEndpoint<TEntity>();
		var content = new StringContent(query.Build(), Encoding.UTF8, "text/plain");

		var response = await client.PostAsync(endpoint, content);

		response.EnsureSuccessStatusCode();

		var result = await response.Content.ReadFromJsonAsync<List<TEntity>>();

		if (result is null)
			throw new InvalidOperationException(
				$"The given query returned a null result for /{endpoint}"); // TODO: i18n

		return result;
	}

	public async Task<Stream> GetImageStreamAsync(string imageId, ImageSize imageSize)
	{
		return await _imageHttpClient.GetStreamAsync($"t_{imageSize.Name}/{imageId}.jpg");
	}

	public async Task<IEnumerable<TEntity>> ChunkedQueryAsync<TEntity>(IEnumerable<IIgdbQueryBuilder> queries)
		where TEntity : BaseIgdbEntity
	{
		const int maxPayloadBytes = 8 * 1024;
		const int maxQueriesPerChunk = MaxConcurrentQueries; // must never exceed ConcurrencyGate's maxCount

		var client = await GetClientAsync();
		var endpoint = "multiquery";
		var endpointForEntity = GetEndpoint<TEntity>();
		List<TEntity> results = [];
		var queryList = queries.ToList();
		var currentChunk = new List<string>();
		var currentChunkSize = 0;

		logger.LogDebug("Starting ChunkedQueryAsync for {EntityType} with {QueryCount} queries", typeof(TEntity).Name,
			queryList.Count);

		async Task PaceRequestAsync()
		{
			await RatePacingLock.WaitAsync();
			try
			{
				var elapsed = DateTimeOffset.UtcNow - _lastRequestTime;
				if (elapsed < MinRequestInterval)
				{
					var waitTime = MinRequestInterval - elapsed;
					logger.LogDebug("Pacing request, waiting {WaitMs}ms before next call to IGDB",
						waitTime.TotalMilliseconds);
					await Task.Delay(waitTime);
				}

				_lastRequestTime = DateTimeOffset.UtcNow;
			}
			finally
			{
				RatePacingLock.Release();
			}
		}

		async Task FlushChunkAsync()
		{
			if (currentChunk.Count == 0)
				return;

			var queryCount = currentChunk.Count;

			// Defensive guard: this invariant must hold or the acquire loop below will deadlock
			// waiting for more permits than the gate can ever provide.
			if (queryCount > MaxConcurrentQueries)
			{
				logger.LogError(
					"Chunk contains {QueryCount} queries, exceeding the concurrency gate's capacity of {MaxConcurrentQueries}. Refusing to send, as this would deadlock.",
					queryCount, MaxConcurrentQueries);
				throw new InvalidOperationException(
					$"Chunk contains {queryCount} queries, exceeding the concurrency gate's capacity of {MaxConcurrentQueries}."); // TODO: i18n
			}

			var content = new StringContent(string.Concat(currentChunk), Encoding.UTF8, "text/plain");

			logger.LogDebug("Flushing chunk of {QueryCount} queries, {ByteSize} bytes for {EntityType}",
				queryCount, currentChunkSize, typeof(TEntity).Name);

			const int maxRetries = 5;
			for (int attempt = 0;; attempt++)
			{
				var acquired = 0;
				try
				{
					for (; acquired < queryCount; acquired++)
					{
						if (!await ConcurrencyGate.WaitAsync(ConcurrencyGateTimeout))
						{
							logger.LogError(
								"Timed out after {TimeoutSeconds}s waiting for IGDB concurrency permit ({Acquired}/{QueryCount} acquired) for {EntityType}",
								ConcurrencyGateTimeout.TotalSeconds, acquired, queryCount, typeof(TEntity).Name);
							throw new TimeoutException(
								$"Timed out waiting for IGDB concurrency permit ({acquired}/{queryCount} acquired)."); // TODO: i18n
						}
					}

					await PaceRequestAsync();
					var response = await client.PostAsync(endpoint, content);

					if (response.StatusCode == HttpStatusCode.TooManyRequests)
					{
						if (attempt >= maxRetries)
						{
							logger.LogError("IGDB rate limit exceeded after {MaxRetries} retries for {EntityType}",
								maxRetries, typeof(TEntity).Name);
							response.EnsureSuccessStatusCode();
						}

						var retryAfter = response.Headers.RetryAfter?.Delta
						                 ?? TimeSpan.FromSeconds(Math.Pow(2, attempt));
						logger.LogWarning(
							"IGDB returned 429 Too Many Requests, retrying in {RetryAfter}s (attempt {Attempt}/{MaxRetries})",
							retryAfter.TotalSeconds, attempt + 1, maxRetries);
						await Task.Delay(retryAfter);
						continue;
					}

					if (response.StatusCode == HttpStatusCode.BadRequest)
					{
						var errors = await response.Content.ReadFromJsonAsync<List<IgdbErrorResponse>>();
						var isConcurrencyError = errors?.Any(e =>
							                         e.Title?.Contains("Too Many Concurrent",
								                         StringComparison.OrdinalIgnoreCase) == true) ??
						                         false;

						if (isConcurrencyError)
						{
							if (attempt >= maxRetries)
							{
								logger.LogError(
									"IGDB concurrency limit exceeded after {MaxRetries} retries for {EntityType}",
									maxRetries, typeof(TEntity).Name);
								throw new InvalidOperationException(
									$"IGDB concurrency limit exceeded after {maxRetries} retries."); // TODO: i18n
							}

							var backoff = TimeSpan.FromSeconds(Math.Pow(2, attempt));
							logger.LogWarning(
								"IGDB returned concurrency limit error, retrying in {Backoff}s (attempt {Attempt}/{MaxRetries}): {Details}",
								backoff.TotalSeconds, attempt + 1, maxRetries, errors?.FirstOrDefault()?.Details);
							await Task.Delay(backoff);
							continue;
						}
					}

					response.EnsureSuccessStatusCode();

					var result = await response.Content.ReadFromJsonAsync<List<MultiQueryResult<TEntity>>>();
					if (result is null)
					{
						logger.LogError("IGDB returned a null multiquery result for endpoint {Endpoint}", endpoint);
						throw new InvalidOperationException(
							$"The given query returned a null result for /{endpoint}"); // TODO: i18n
					}

					var entities = result.SelectMany(r => r.Results).ToList();
					logger.LogDebug("Chunk succeeded, received {EntityCount} entities for {EntityType}", entities.Count,
						typeof(TEntity).Name);
					results.AddRange(entities);
					break;
				}
				finally
				{
					ConcurrencyGate.Release(acquired);
				}
			}

			currentChunk.Clear();
			currentChunkSize = 0;
		}

		int i = 0;
		foreach (var query in queryList)
		{
			var queryString = $"query {endpointForEntity} \"{nameof(TEntity)} chunk {i}\" " + "{" + query.Build() +
			                  "};";
			var queryBytes = Encoding.UTF8.GetByteCount(queryString);

			bool wouldExceedBytes = currentChunk.Count > 0 && currentChunkSize + queryBytes > maxPayloadBytes;
			bool wouldExceedCount = currentChunk.Count >= maxQueriesPerChunk;

			if (currentChunk.Count > 0 && (wouldExceedBytes || wouldExceedCount))
			{
				await FlushChunkAsync();
				i = 0; // reset numbering per physical request if your query naming needs to be scoped per-request
			}

			currentChunk.Add(queryString);
			currentChunkSize += queryBytes;
			i++;
		}

		await FlushChunkAsync();

		logger.LogDebug("ChunkedQueryAsync completed for {EntityType}, returning {ResultCount} total entities",
			typeof(TEntity).Name, results.Count);
		return results;
	}


	private async Task<HttpClient> GetClientAsync()
	{
		if (_httpClient.BaseAddress is null)
		{
			_httpClient.BaseAddress = new Uri(IgdbEndpoint);
			_httpClient.DefaultRequestHeaders.Add("Client-ID", Env.GetString("CLIENT_ID"));
		}

		_httpClient.DefaultRequestHeaders.Authorization ??=
			new AuthenticationHeaderValue("Bearer", await tokenManager.GetTokenAsync());

		return _httpClient;
	}

	private static HttpClient GetImageClient()
	{
		var httpClient = new HttpClient();

		httpClient.BaseAddress = new Uri(IgdbImageEndpoint);

		return httpClient;
	}


	private static string GetEndpoint<T>() where T : BaseIgdbEntity
	{
		var endpoint = typeof(T).GetCustomAttribute<IgdbEndpointAttribute>();

		if (endpoint is null)
			throw new InvalidOperationException(
				$"The given type doesn't have it's endpoint mapped. ({typeof(T).Name})"); //TODO: i18n

		return endpoint.EndpointName;
	}

	public void Dispose()
	{
		_httpClient.Dispose();
		_imageHttpClient.Dispose();
	}

	private sealed record IgdbErrorResponse
	{
		public string? Title { get; init; }
		public int Status { get; init; }
		public string? Cause { get; init; }
		public string? Details { get; init; }
	}
}