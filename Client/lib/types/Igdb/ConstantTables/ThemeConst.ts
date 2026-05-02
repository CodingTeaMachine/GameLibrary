import type { Theme } from "~/lib/types/Igdb/Models";

export const ThemeConst = {
	Action: {
		id: 1,
		name: "Action",
	},

	Fantasy: {
		id: 17,
		name: "Fantasy",
	},

	ScienceFiction: {
		id: 18,
		name: "Science fiction",
	},

	Horror: {
		id: 19,
		name: "Horror",
	},

	Thriller: {
		id: 20,
		name: "Thriller",
	},

	Survival: {
		id: 21,
		name: "Survival",
	},

	Historical: {
		id: 22,
		name: "Historical",
	},

	Stealth: {
		id: 23,
		name: "Stealth",
	},

	Comedy: {
		id: 27,
		name: "Comedy",
	},

	Business: {
		id: 28,
		name: "Business",
	},

	Drama: {
		id: 31,
		name: "Drama",
	},

	NonFiction: {
		id: 32,
		name: "Non-fiction",
	},

	Sandbox: {
		id: 33,
		name: "Sandbox",
	},

	Educational: {
		id: 34,
		name: "Educational",
	},

	Kids: {
		id: 35,
		name: "Kids",
	},

	OpenWorld: {
		id: 38,
		name: "Open world",
	},

	Warfare: {
		id: 39,
		name: "Warfare",
	},

	Party: {
		id: 40,
		name: "Party",
	},

	FourX: {
		id: 41,
		name: "4X (explore, expand, exploit, and exterminate)",
	},

	Erotic: {
		id: 42,
		name: "Erotic",
	},

	Mystery: {
		id: 43,
		name: "Mystery",
	},

	Romance: {
		id: 44,
		name: "Romance",
	},

} as const satisfies Record<string, Theme>;

export const AllThemes: readonly Theme[] = Object.values(ThemeConst);
