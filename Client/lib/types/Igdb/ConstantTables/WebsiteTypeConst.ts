import type { WebsiteType } from "~/lib/types/Igdb/Models";

export const WebsiteTypeConst = {
	OfficialWebsite: {
		id: 1,
		type: "Official Website",
	},

	CommunityWiki: {
		id: 2,
		type: "Community Wiki",
	},

	Wikipedia: {
		id: 3,
		type: "Wikipedia",
	},

	Facebook: {
		id: 4,
		type: "Facebook",
	},

	Twitter: {
		id: 5,
		type: "Twitter",
	},

	Twitch: {
		id: 6,
		type: "Twitch",
	},

	Instagram: {
		id: 8,
		type: "Instagram",
	},

	YouTube: {
		id: 9,
		type: "YouTube",
	},

	AppStoreIphone: {
		id: 10,
		type: "App Store (iPhone)",
	},

	AppStoreIpad: {
		id: 11,
		type: "App Store (iPad)",
	},

	GooglePlay: {
		id: 12,
		type: "Google Play",
	},

	Steam: {
		id: 13,
		type: "Steam",
	},

	Subreddit: {
		id: 14,
		type: "Subreddit",
	},

	Itch: {
		id: 15,
		type: "Itch",
	},

	Epic: {
		id: 16,
		type: "Epic",
	},

	Gog: {
		id: 17,
		type: "GOG",
	},

	Discord: {
		id: 18,
		type: "Discord",
	},

	Bluesky: {
		id: 19,
		type: "Bluesky",
	},

	Xbox: {
		id: 22,
		type: "Xbox",
	},

	Playstation: {
		id: 23,
		type: "Playstation",
	},

	Nintendo: {
		id: 24,
		type: "Nintendo",
	},

	Meta: {
		id: 25,
		type: "Meta",
	},

} as const satisfies Record<string, WebsiteType>;

export const AllWebsiteTypes: readonly WebsiteType[] = Object.values(WebsiteTypeConst);
