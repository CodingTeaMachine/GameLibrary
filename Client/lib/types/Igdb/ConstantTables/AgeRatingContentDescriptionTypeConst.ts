import type { AgeRatingContentDescriptionType } from "~/lib/types/Igdb/Models";

export const AgeRatingContentDescriptionTypeConst = {
	Content: {
		id: 1,
		name: "Content",
	},

	InteractiveElement: {
		id: 2,
		name: "Interactive Element",
	},

} as const satisfies Record<string, AgeRatingContentDescriptionType>;

export const AllAgeRatingContentDescriptionTypes: readonly AgeRatingContentDescriptionType[] = Object.values(AgeRatingContentDescriptionTypeConst);
