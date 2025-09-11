using Backend.Domain.LibraryProviders.Logins;
using Backend.Domain.User.Session;
using Backend.Exceptions.HttpError;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Domain.LibraryProviders.Steam;

[ApiController]
[Route("api/LibraryProvider/[controller]")]
public class SteamController(
	ISteamService service,
	IHttpClientFactory httpClientFactory,
	ILogger<SteamController> logger,
	IConfiguration configuration) : ControllerBase
{
	[HttpGet("Login")]
	public IActionResult Login([FromQuery] string returnUrl = "/")
	{
		var steamLoginUrl = service.GetSteamUrl(returnUrl);
		return Ok(new { loginUrl = steamLoginUrl });
	}
	
	[HttpGet("Callback")]
	public async Task<IActionResult> Callback([FromQuery] string returnUrl = "/")
	{
		var isValid = await VerifyOpenIdResponse();

		if (!isValid)
		{
			throw new ApiException("Invalid Steam OpenID response");
		}
		
		var steamId = service.GetSteamIdFromClaimsAsync(HttpContext);

		if (string.IsNullOrEmpty(steamId))
		{
			throw new ApiException("Could not extract Steam ID from OpenId response");
		}
		
		logger.LogInformation("Steam Id successfully requested! ({SteamId})", steamId);
		
		var redirectUrl = returnUrl + "?steamId=" + steamId;
		return Redirect(redirectUrl);
	}

	private async Task<bool> VerifyOpenIdResponse()
	{
		var queryParams = HttpContext.Request.Query;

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