// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { AgeRatingContentDescriptionType } from "./AgeRatingContentDescriptionType";
import type { AgeRatingOrganization } from "./AgeRatingOrganization";

export interface AgeRatingContentDescriptionV2 extends BaseIgdbEntity {
	description?: string | null;
	organization?: AgeRatingOrganization | null;
	updatedAt?: string | null;
	descriptionType?: AgeRatingContentDescriptionType | null;
}