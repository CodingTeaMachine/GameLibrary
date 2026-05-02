// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { ContentSafetyRating } from "./ContentSafetyRating";

export interface ContentSafetyRatingDimension extends BaseIgdbEntity {
	contentSafetyRating?: ContentSafetyRating | null;
	value?: number | null;
	description?: string | null;
	updatedAt?: string | null;
}