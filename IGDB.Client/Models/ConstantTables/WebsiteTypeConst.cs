using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class WebsiteTypeConst
{
	public static readonly WebsiteType OfficialWebsite = new()
	{
		Id = 1,
		Type = "Official Website"
	};

	public static readonly WebsiteType CommunityWiki = new()
	{
		Id = 2,
		Type = "Community Wiki"
	};

	public static readonly WebsiteType Wikipedia = new()
	{
		Id = 3,
		Type = "Wikipedia"
	};

	public static readonly WebsiteType Facebook = new()
	{
		Id = 4,
		Type = "Facebook"
	};

	public static readonly WebsiteType Twitter = new()
	{
		Id = 5,
		Type = "Twitter"
	};

	public static readonly WebsiteType Twitch = new()
	{
		Id = 6,
		Type = "Twitch"
	};

	public static readonly WebsiteType Instagram = new()
	{
		Id = 8,
		Type = "Instagram"
	};

	public static readonly WebsiteType YouTube = new()
	{
		Id = 9,
		Type = "YouTube"
	};

	public static readonly WebsiteType AppStoreIphone = new()
	{
		Id = 10,
		Type = "App Store (iPhone)"
	};

	public static readonly WebsiteType AppStoreIpad = new()
	{
		Id = 11,
		Type = "App Store (iPad)"
	};

	public static readonly WebsiteType GooglePlay = new()
	{
		Id = 12,
		Type = "Google Play"
	};

	public static readonly WebsiteType Steam = new()
	{
		Id = 13,
		Type = "Steam"
	};

	public static readonly WebsiteType Subreddit = new()
	{
		Id = 14,
		Type = "Subreddit"
	};

	public static readonly WebsiteType Itch = new()
	{
		Id = 15,
		Type = "Itch"
	};

	public static readonly WebsiteType Epic = new()
	{
		Id = 16,
		Type = "Epic"
	};

	public static readonly WebsiteType Gog = new()
	{
		Id = 17,
		Type = "GOG"
	};

	public static readonly WebsiteType Discord = new()
	{
		Id = 18,
		Type = "Discord"
	};

	public static readonly WebsiteType Bluesky = new()
	{
		Id = 19,
		Type = "Bluesky"
	};

	public static readonly WebsiteType Xbox = new()
	{
		Id = 22,
		Type = "Xbox"
	};

	public static readonly WebsiteType Playstation = new()
	{
		Id = 23,
		Type = "Playstation"
	};

	public static readonly WebsiteType Nintendo = new()
	{
		Id = 24,
		Type = "Nintendo"
	};

	public static readonly WebsiteType Meta = new()
	{
		Id = 25,
		Type = "Meta"
	};

	public static readonly IReadOnlyCollection<WebsiteType> All =
	[
		OfficialWebsite, CommunityWiki, Wikipedia, Facebook, Twitter, Twitch,
		Instagram, YouTube, AppStoreIphone, AppStoreIpad, GooglePlay, Steam,
		Subreddit, Itch, Epic, Gog, Discord, Bluesky,
		Xbox, Playstation, Nintendo, Meta
	];
}