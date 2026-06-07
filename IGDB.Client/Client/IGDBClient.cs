using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using DotNetEnv;
using IGDB.Client.Attributes;
using IGDB.Client.Models;
using IGDB.Client.Models.Helpers;
using IGDB.Client.TokenManager;

namespace IGDB.Client.Client;

public sealed class IgdbClient(ITokenManager tokenManager) : IIgdbClient, IDisposable
{
	private const string
		IgdbEndpoint = "https://api.igdb.com/v4/"; // TODO: Move into a config file instead of a constant string

	private const string
		IgdbImageEndpoint =
			"https://images.igdb.com/igdb/image/upload/"; // TODO: Move into a config file instead of a constant string

	private readonly HttpClient _httpClient = new();
	private readonly HttpClient _imageHttpClient = GetImageClient();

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
		var client = await GetClientAsync();
		var endpoint = "multiquery";
		var endpointForEntity = GetEndpoint<TEntity>();

		var contentStringBuilder = new StringBuilder();

		var igdbQueryBuilders = queries as IIgdbQueryBuilder[] ?? queries.ToArray();
		for (int i = 0; i < igdbQueryBuilders.Count(); i++)
		{
			contentStringBuilder.AppendLine($"query {endpointForEntity} \"{nameof(TEntity)} chunk {i}\" " + "{");
			contentStringBuilder.Append(igdbQueryBuilders[i].Build());
			contentStringBuilder.Append("};");
		}

		var content = new StringContent(contentStringBuilder.ToString(), Encoding.UTF8, "text/plain");

		var response = await client.PostAsync(endpoint, content);

		response.EnsureSuccessStatusCode();

		var result = await response.Content.ReadFromJsonAsync<List<MultiQueryResult<TEntity>>>();

		if (result is null)
			throw new InvalidOperationException(
				$"The given query returned a null result for /{endpoint}"); // TODO: i18n

		return result.SelectMany(r => r.Results).ToList();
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
}