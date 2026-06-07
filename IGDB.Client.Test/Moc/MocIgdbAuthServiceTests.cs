using IGDB.Client.Models.Auth;
using IGDB.Moc.Data;
using IGDB.Moc.Services.Auth;
using JetBrains.Annotations;
using Microsoft.Extensions.Options;

namespace IGDB.Client.Test.Moc;

[TestSubject(typeof(IgdbAuthService))]
public class MocIgdbAuthServiceTests : TestBase
{
	private readonly IgdbAuthService _sut;

	private const string AccessToken = "TEST_ACCESS_TOKEN";

	public MocIgdbAuthServiceTests()
	{
		var options = Options.Create(new MocAuthOptions
		{
			SimulateExpired = false,
			AccessToken = AccessToken,
			ExpiresIn = 999999
		});
		_sut = new IgdbAuthService(options);
	}


	[Fact]
	public async Task LoginAsync_ReturnsLoginOutput()
	{
		var result = await _sut.LoginAsync(new LoginInput
		(
			ClientId: "moc-client-id",
			ClientSecret: "moc-client-secret"
		));

		Assert.NotNull(result);
		Assert.IsType<LoginOutput>(result);
	}

	[Fact]
	public async Task LoginAsync_ReturnsAccessToken()
	{
		var result = await _sut.LoginAsync(new LoginInput
		(
			ClientId: "moc-client-id",
			ClientSecret: "moc-client-secret"
		));

		Assert.Equal(AccessToken, result.AccessToken);
	}

	[Fact]
	public async Task LoginAsync_WhenSimulateExpired_ReturnsZeroExpiry()
	{
		var options = Options.Create(new MocAuthOptions { SimulateExpired = true });
		var sut = new IgdbAuthService(options);

		var result = await sut.LoginAsync(new LoginInput
		(
			ClientId: "moc-client-id",
			ClientSecret: "moc-client-secret"
		));

		Assert.Equal(0, result.ExpiresIn);
	}
}