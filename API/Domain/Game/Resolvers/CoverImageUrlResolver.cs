using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

namespace API.Domain.Game.Resolvers;

public class CoverImageUrlResolver(IServer server) : ICoverImageUrlResolver
{
	public string? GetImageUrl(string? imageId)
	{
		if (imageId == null)
			return null;

		var addresses = server.Features.Get<IServerAddressesFeature>();
		var baseUrl = addresses?.Addresses.FirstOrDefault();

		return $"{baseUrl}/api/games/image/cover/{imageId}";
	}
}