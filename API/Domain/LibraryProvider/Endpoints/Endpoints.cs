using ApiCommon;
using Common.Attributes;

namespace API.Domain.LibraryProvider.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoint = builder.MapGroup("/library-providers")
			.WithOpenApi();

		endpoint.MapAuthorizedGroup()
			.MapEndpoint<GetList>();
	}
}