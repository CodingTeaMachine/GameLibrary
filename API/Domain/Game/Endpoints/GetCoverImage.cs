using API.Data.Converters.Configuration;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.HttpLogging;

namespace API.Domain.Game.Endpoints;

public class GetCoverImage : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/image/cover/{imageId}", Handle);

	private static Results<NotFound, FileStreamHttpResult> Handle(
		[FromRoute] string imageId,
		[FromServices] IOptions<ImageStorageConfiguration> imageStorageConfiguration)
	{
		var path = Path.Join(imageStorageConfiguration.Value.CoverImages, imageId + ".jpg");

		if (!File.Exists(path))
			return TypedResults.NotFound();
		
		Stream coverImageStream = File.OpenRead(path);
		return TypedResults.File(coverImageStream, contentType: "image/jpeg");
	}
}