using API.Domain.Storefront;
using API.Domain.Storefront.Models;

namespace API.Data.Seeders;

public static class StorefrontSeeder
{
	public static Storefront[] StorefrontSeed { get; } =
	[
		new() { Id = Storefronts.Steam, UrlName = "steam", Name = "Steam", LibraryType = StorefrontType.SyncSupported },
		new()
		{
			Id = Storefronts.GiantBomb, UrlName = "giant-bomb", Name = "GiantBomb",
			LibraryType = StorefrontType.ManualOnly
		},
		new() { Id = Storefronts.Gog, UrlName = "gog", Name = "GOG", LibraryType = StorefrontType.ManualOnly },
		new()
		{
			Id = Storefronts.Youtube, UrlName = "youtube", Name = "Youtube", LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.Microsoft, UrlName = "microsoft", Name = "Microsoft Store",
			LibraryType = StorefrontType.ManualOnly
		},
		new() { Id = Storefronts.Apple, UrlName = "apple", Name = "Apple", LibraryType = StorefrontType.ManualOnly },
		new() { Id = Storefronts.Twitch, UrlName = "twitch", Name = "Twitch", LibraryType = StorefrontType.ManualOnly },
		new()
		{
			Id = Storefronts.Android, UrlName = "android", Name = "Android", LibraryType = StorefrontType.ManualOnly
		},
		new() { Id = Storefronts.Amazon, UrlName = "amazon", Name = "Amazon", LibraryType = StorefrontType.ManualOnly },
		new()
		{
			Id = Storefronts.AmazonLuna, UrlName = "amazon-luna", Name = "Amazon Luna",
			LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.AmazonAdg, UrlName = "amazon-adg", Name = "Amazon ADG",
			LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.EpicGamesStore, UrlName = "epic-games-store", Name = "Epic Games Store",
			LibraryType = StorefrontType.SyncSupported
		},
		new() { Id = Storefronts.Oculus, UrlName = "oculus", Name = "Oculus", LibraryType = StorefrontType.ManualOnly },
		new() { Id = Storefronts.Utomik, UrlName = "utomik", Name = "Utomik", LibraryType = StorefrontType.ManualOnly },
		new() { Id = Storefronts.Itchio, UrlName = "itchio", Name = "Itchio", LibraryType = StorefrontType.ManualOnly },
		new()
		{
			Id = Storefronts.XboxMarketplace, UrlName = "xbox-marketplace", Name = "Xbox Marketplace",
			LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.Kartridge, UrlName = "kartridge", Name = "Kartridge",
			LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.PlaystationStore, UrlName = "playstation-store", Name = "Playstation Store",
			LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.FocusEntertainment, UrlName = "focus-entertainment", Name = "Focus Entertainment",
			LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.XboxGamePassUltimateCloud, UrlName = "xbox-game-pass-ultimate-cloud",
			Name = "Xbox Game Pass Ultimate Cloud", LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.GameJolt, UrlName = "game-jolt", Name = "GameJolt", LibraryType = StorefrontType.ManualOnly
		},
		new()
		{
			Id = Storefronts.Igdb, UrlName = "igdb", Name = "IGDB.Client", LibraryType = StorefrontType.ManualOnly
		},
	];
}