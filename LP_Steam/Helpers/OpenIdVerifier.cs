using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace LP_Steam.Helpers;

public class OpenIdVerifier(IHttpClientFactory httpClientFactory, IConfiguration configuration)
{
	public async Task<bool> Verify(IQueryCollection queryParams)
	{
		// Build verification request
		var verificationParams = queryParams
			.Where(param => param.Key.StartsWith("openid."))
			.Select(param => new KeyValuePair<string, string>(param.Key, param.Value!))
			.ToList();
		
		verificationParams.RemoveAll(kvp => kvp.Key == "openid.mode");
		verificationParams.Add(new KeyValuePair<string, string>("openid.mode", "check_authentication"));
		
		using var httpClient = httpClientFactory.CreateClient();
		var response = await httpClient.PostAsync(configuration["LibraryProviders:Steam:LoginUrl"], 
			new FormUrlEncodedContent(verificationParams));

		var content = await response.Content.ReadAsStringAsync();
		return content.Contains("is_valid:true");
	}
}