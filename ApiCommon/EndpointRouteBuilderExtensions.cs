using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.OpenApi.Models;

namespace ApiCommon;

public static class EndpointRouteBuilderExtensions
{
	
	private static readonly OpenApiSecurityScheme SecurityScheme = new()
	{
		Type = SecuritySchemeType.Http,
		Name = JwtBearerDefaults.AuthenticationScheme,
		Scheme = JwtBearerDefaults.AuthenticationScheme,
		Reference = new()
		{
			Type = ReferenceType.SecurityScheme,
			Id = JwtBearerDefaults.AuthenticationScheme
		}
	};
	
	public static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder builder) where TEndpoint : IEndpoint 
	{
		TEndpoint.Map(builder);
		return builder;
	}
	
	public static RouteGroupBuilder MapPublicGroup(this IEndpointRouteBuilder app, string? prefix = null)
	{
		return app.MapGroup(prefix ?? string.Empty)
			.WithOpenApi()
			.AllowAnonymous();
	}
	
	public static RouteGroupBuilder MapAuthorizedGroup(this IEndpointRouteBuilder app, string? prefix = null)
	{
		return app.MapGroup(prefix ?? string.Empty)
			.RequireAuthorization()
			.WithOpenApi(x => new(x)
			{
				Security = [new() { [SecurityScheme] = [] }],
			});
	}
	
}