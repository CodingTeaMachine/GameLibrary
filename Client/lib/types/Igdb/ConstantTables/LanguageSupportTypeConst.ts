import type { LanguageSupportType } from "~/lib/types/Igdb/Models";

export const LanguageSupportTypeConst = {
	Audio: {
		id: 1,
		name: "Audio",
	},

	Subtitles: {
		id: 2,
		name: "Subtitles",
	},

	Interface: {
		id: 3,
		name: "Interface",
	},

} as const satisfies Record<string, LanguageSupportType>;

export const AllLanguageSupportTypes: readonly LanguageSupportType[] = Object.values(LanguageSupportTypeConst);
