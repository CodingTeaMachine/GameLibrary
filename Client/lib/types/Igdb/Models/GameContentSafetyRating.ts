// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { ContentSafetyRating } from "./ContentSafetyRating";
import type { ContentSafetyRatingDimension } from "./ContentSafetyRatingDimension";
import type { Game } from "./Game";

export interface GameContentSafetyRating extends BaseIgdbEntity {
	game?: Game | null;
	contentSafetyRatingDimension?: ContentSafetyRatingDimension | null;
	contentSafetyRating?: ContentSafetyRating | null;
	updatedAt?: string | null;
}