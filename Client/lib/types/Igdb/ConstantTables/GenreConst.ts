import type { Genre } from "~/lib/types/Igdb/Models";

export const GenreConst = {
	PointAndClick: {
		id: 2,
		name: "Point-and-click",
		slug: "point-and-click",
	},

	Fighting: {
		id: 4,
		name: "Fighting",
		slug: "fighting",
	},

	Shooter: {
		id: 5,
		name: "Shooter",
		slug: "shooter",
	},

	Music: {
		id: 7,
		name: "Music",
		slug: "music",
	},

	Platform: {
		id: 8,
		name: "Platform",
		slug: "platform",
	},

	Puzzle: {
		id: 9,
		name: "Puzzle",
		slug: "puzzle",
	},

	Racing: {
		id: 10,
		name: "Racing",
		slug: "racing",
	},

	RealTimeStrategy: {
		id: 11,
		name: "Real Time Strategy (RTS)",
		slug: "real-time-strategy-rts",
	},

	RolePlayingRpg: {
		id: 12,
		name: "Role-playing (RPG)",
		slug: "role-playing-rpg",
	},

	Simulator: {
		id: 13,
		name: "Simulator",
		slug: "simulator",
	},

	Sport: {
		id: 14,
		name: "Sport",
		slug: "sport",
	},

	Strategy: {
		id: 15,
		name: "Strategy",
		slug: "strategy",
	},

	TurnBasedStrategy: {
		id: 16,
		name: "Turn-based strategy (TBS)",
		slug: "turn-based-strategy-tbs",
	},

	Tactical: {
		id: 24,
		name: "Tactical",
		slug: "tactical",
	},

	HackAndSlash: {
		id: 25,
		name: "Hack and slash/Beat 'em up",
		slug: "hack-and-slash-beat-em-up",
	},

	QuizTrivia: {
		id: 26,
		name: "Quiz/Trivia",
		slug: "quiz-trivia",
	},

	Pinball: {
		id: 30,
		name: "Pinball",
		slug: "pinball",
	},

	Adventure: {
		id: 31,
		name: "Adventure",
		slug: "adventure",
	},

	Indie: {
		id: 32,
		name: "Indie",
		slug: "indie",
	},

	Arcade: {
		id: 33,
		name: "Arcade",
		slug: "arcade",
	},

	VisualNovel: {
		id: 34,
		name: "Visual Novel",
		slug: "visual-novel",
	},

	CardAndBoardGame: {
		id: 35,
		name: "Card & Board Game",
		slug: "card-and-board-game",
	},

	Moba: {
		id: 36,
		name: "MOBA",
		slug: "moba",
	},

} as const satisfies Record<string, Genre>;

export const AllGenres: readonly Genre[] = Object.values(GenreConst);
