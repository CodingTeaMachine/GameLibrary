using ApiCommon;
using Common.Attributes;

namespace API.Domain.LibraryProviderConnection.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoint = builder.MapGroup("/library-provider-connections");

		endpoint
			.MapAuthorizedGroup()
			.MapEndpoint<PostConnect>();
		
	}
}