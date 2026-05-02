import type { GameType } from "~/lib/types/Igdb/Models";

export const GameTypeConst = {
	MainGame: {
		id: 0,
		type: "Main Game",
	},

	Dlc: {
		id: 1,
		type: "DLC",
	},

	Expansion: {
		id: 2,
		type: "Expansion",
	},

	Bundle: {
		id: 3,
		type: "Bundle",
	},

	StandaloneExpansion: {
		id: 4,
		type: "Standalone Expansion",
	},

	Mod: {
		id: 5,
		type: "Mod",
	},

	Episode: {
		id: 6,
		type: "Episode",
	},

	Season: {
		id: 7,
		type: "Season",
	},

	Remake: {
		id: 8,
		type: "Remake",
	},

	Remaster: {
		id: 9,
		type: "Remaster",
	},

} as const satisfies Record<string, GameType>;

export const AllGameTypes: readonly GameType[] = Object.values(GameTypeConst);
