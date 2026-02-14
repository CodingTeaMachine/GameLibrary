using Microsoft.AspNetCore.Routing;

namespace ApiCommon;

public interface IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder);

}