using Microsoft.Extensions.Configuration;

namespace IGDB.Client.Test;

public abstract class TestBase
{
	protected IConfiguration Configuration { get; } = new ConfigurationBuilder()
		.AddJsonFile("appsettings.Test.json", optional: false)
		.Build();
}