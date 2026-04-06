using API.Data.DataHandling.SortAndFilter;

namespace API.Domain.User.OwnedGames.Models;

public class UserOwnedGameOnStorefrontQueryOptions : AItemQueryOptions<UserOwnedGameOnStorefront>
{
	public static readonly UserOwnedGameOnStorefrontQueryOptions Instance = new();

	public override HashSet<string> SortableFields =>
	[
		F(x => x.Game.Name)
	];

	public override HashSet<string> FilterableFields =>
	[
		F(x => x.StorefrontId),
		F(x => x.Game.Name)
	];
}