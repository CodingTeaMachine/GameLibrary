import type { BaseDbEntity } from "~/lib/types/BaseDbEntity";
import type { AgeRatingCategory, AgeRatingContentDescriptionV2, AgeRatingOrganization } from "~/lib/types/Igdb/Models";

export type AgeRating = {
	Synopsis: string | null,
	Category: AgeRatingCategory | null,
	Organization: AgeRatingOrganization | null,
	Descriptions: AgeRatingContentDescriptionV2[],
} & BaseDbEntity