namespace API.Domain.Game.Resolvers;

public interface ICoverImageUrlResolver
{
	string? GetImageUrl(string? imageId);
}