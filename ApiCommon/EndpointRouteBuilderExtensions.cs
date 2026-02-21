using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.OpenApi;

namespace ApiCommon;

public static class EndpointRouteBuilderExtensions
{

	private static readonly OpenApiSecuritySchemeReference SecurityScheme = new("AccessToken");
	
	public static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder builder) where TEndpoint : IEndpoint 
	{
		TEndpoint.Map(builder);
		return builder;
	}
	
	public static RouteGroupBuilder MapPublicGroup(this IEndpointRouteBuilder app, string? prefix = null)
	{
		return app.MapGroup(prefix ?? string.Empty)
			.AllowAnonymous();
	}
	
	public static RouteGroupBuilder MapAuthorizedGroup(this IEndpointRouteBuilder app, string? prefix = null)
	{
		return app.MapGroup(prefix ?? string.Empty)
			.RequireAuthorization()
			.AddOpenApiOperationTransformer((opperation, context, ct) =>
			{
				opperation.Security = [new() { [SecurityScheme] = [] }];
				
				return Task.CompletedTask;
			});
	}
	
}