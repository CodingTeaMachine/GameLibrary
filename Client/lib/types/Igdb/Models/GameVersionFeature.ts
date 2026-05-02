// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { GameVersionFeatureCategoryEnum } from "./GameVersionFeatureCategoryEnum";
import type { GameVersionFeatureValue } from "./GameVersionFeatureValue";

export interface GameVersionFeature extends BaseIgdbEntity {
	category?: GameVersionFeatureCategoryEnum | null;
	description?: string | null;
	position?: number | null;
	title?: string | null;
	values?: GameVersionFeatureValue[] | null;
}