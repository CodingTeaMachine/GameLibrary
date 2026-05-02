// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { AgeRatingOrganization } from "./AgeRatingOrganization";

export interface AgeRatingCategory extends BaseIgdbEntity {
	rating?: string | null;
	organization?: AgeRatingOrganization | null;
	updatedAt?: string | null;
}