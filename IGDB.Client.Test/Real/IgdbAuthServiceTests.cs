using IGDB.Client.Models.Auth;
using IGDB.Client.Services.Auth;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging.Abstractions;

namespace IGDB.Client.Test.Real;

[TestSubject(typeof(IgdbAuthService))]
public class IgdbAuthServiceTests : TestBase
{
	private readonly IgdbAuthService _sut = new(new HttpClient(), NullLogger<IgdbAuthService>.Instance);

	[Fact]
	public async Task LoginAsync_ReturnsLoginOutput()
	{
		var result = await _sut.LoginAsync(new LoginInput
		(
			ClientId: Configuration["Igdb:ClientId"]!,
			ClientSecret: Configuration["Igdb:ClientSecret"]!
		));

		Assert.NotNull(result);
		Assert.IsType<LoginOutput>(result);
	}

	[Fact]
	public async Task LoginAsync_ReturnsNonEmptyAccessToken()
	{
		var result = await _sut.LoginAsync(new LoginInput
		(
			ClientId: Configuration["Igdb:ClientId"]!,
			ClientSecret: Configuration["Igdb:ClientSecret"]!
		));

		Assert.NotNull(result.AccessToken);
		Assert.NotEmpty(result.AccessToken);
	}

	[Fact]
	public async Task LoginAsync_ReturnsPositiveExpiry()
	{
		var result = await _sut.LoginAsync(new LoginInput
		(
			ClientId: Configuration["Igdb:ClientId"]!,
			ClientSecret: Configuration["Igdb:ClientSecret"]!
		));

		Assert.True(result.ExpiresIn > 0);
	}

	[Fact]
	public async Task LoginAsync_WithInvalidCredentials_ThrowsHttpRequestException()
	{
		await Assert.ThrowsAsync<HttpRequestException>(() =>
			_sut.LoginAsync(new LoginInput
			(
				ClientId: "invalid-id",
				ClientSecret: "invalid-secret"
			)));
	}
}