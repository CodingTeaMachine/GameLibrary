using System.ComponentModel.DataAnnotations;
using API.Domain.User.Auth.Models.Dto;
using API.Domain.User.Auth.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.User.Auth.Endpoints;

public sealed class PostRegister : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app
		.MapPost("/register", HandleAsync);

	private sealed record Input(
		[Required] [EmailAddress] string Email, 
		[Required] string Password,
		[Required] string FirstName,
		[Required] string LastName,
		[Required] string Username);
	
	private static async Task<Ok> HandleAsync(
		[FromServices] IAuthService service,
		[FromBody] Input request
	)
	{
		await service.Register(MapInputToDto(request));
		return TypedResults.Ok();
	}

	private static RegistrationDto MapInputToDto(Input request)
	{
		return new RegistrationDto
		{
			Email = request.Email,
			Password = request.Password,
			FirstName = request.FirstName,
			LastName = request.LastName,
			Username = request.Username
		};
	}
}