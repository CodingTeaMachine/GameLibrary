using Microsoft.AspNetCore.Routing;

namespace ApiCommon;

public interface IEndpoint
{
	static abstract void Map(IEndpointRouteBuilder app);
}