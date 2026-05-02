// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { AgeRatingCategory } from "./AgeRatingCategory";
import type { AgeRatingContentDescriptionV2 } from "./AgeRatingContentDescriptionV2";
import type { AgeRatingOrganization } from "./AgeRatingOrganization";

export interface AgeRating extends BaseIgdbEntity {
	ratingCoverUrl?: string | null;
	synopsis?: string | null;
	organization?: AgeRatingOrganization | null;
	ratingCategory?: AgeRatingCategory | null;
	ratingContentDescriptions?: AgeRatingContentDescriptionV2[] | null;
}