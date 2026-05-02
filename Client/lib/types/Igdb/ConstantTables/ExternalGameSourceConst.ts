import type { ExternalGameSource } from "~/lib/types/Igdb/Models";

export const ExternalGameSourceConst = {
	Steam: {
		id: 1,
		name: "Steam",
	},

	GiantBomb: {
		id: 3,
		name: "GiantBomb",
	},

	Gog: {
		id: 5,
		name: "GOG",
	},

	Youtube: {
		id: 10,
		name: "Youtube",
	},

	Microsoft: {
		id: 11,
		name: "Microsoft",
	},

	Apple: {
		id: 13,
		name: "Apple",
	},

	Twitch: {
		id: 14,
		name: "Twitch",
	},

	Android: {
		id: 15,
		name: "Android",
	},

	Amazon: {
		id: 20,
		name: "Amazon",
	},

	AmazonLuna: {
		id: 22,
		name: "Amazon Luna",
	},

	AmazonAdg: {
		id: 23,
		name: "Amazon ADG",
	},

	EpicGamesStore: {
		id: 26,
		name: "Epic Games Store",
	},

	Oculus: {
		id: 28,
		name: "Oculus",
	},

	Utomik: {
		id: 29,
		name: "Utomik",
	},

	Itchio: {
		id: 30,
		name: "Itchio",
	},

	XboxMarketplace: {
		id: 31,
		name: "Xbox Marketplace",
	},

	Kartridge: {
		id: 32,
		name: "Kartridge",
	},

	PlaystationStoreUs: {
		id: 36,
		name: "Playstation Store US",
	},

	FocusEntertainment: {
		id: 37,
		name: "Focus Entertainment",
	},

	XboxGamePassUltimateCloud: {
		id: 54,
		name: "Xbox Game Pass Ultimate Cloud",
	},

	GameJolt: {
		id: 55,
		name: "GameJolt",
	},

	Igdb: {
		id: 121,
		name: "IGDB",
	},

} as const satisfies Record<string, ExternalGameSource>;

export const AllExternalGameSources: readonly ExternalGameSource[] = Object.values(ExternalGameSourceConst);
