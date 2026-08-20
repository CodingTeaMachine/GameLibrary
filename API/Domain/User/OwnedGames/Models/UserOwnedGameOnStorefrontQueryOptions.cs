using API.Data.DataHandling.SortAndFilter;
using API.Data.DataHandling.SortAndFilter.Sort;

namespace API.Domain.User.OwnedGames.Models;

public class UserOwnedGameOnStorefrontQueryOptions : AItemQueryOptions<UserOwnedGameOnStorefront>
{
	public static readonly UserOwnedGameOnStorefrontQueryOptions Instance = new();

	public override IReadOnlyDictionary<string, SortStrategy> SortableFields => new Dictionary<string, SortStrategy>
	{
		[F(x => x.Game.Name)] = SortStrategy.OrdinalCaseInsensitive
	};

	public override HashSet<string> FilterableFields =>
	[
		F(x => x.StorefrontId),
		F(x => x.Game.Name)
	];
}