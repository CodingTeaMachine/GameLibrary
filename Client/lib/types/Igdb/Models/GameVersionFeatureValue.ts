// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Game } from "./Game";
import type { GameVersionFeature } from "./GameVersionFeature";
import type { GameVersionFeatureValueIncludedFeatureEnum } from "./GameVersionFeatureValueIncludedFeatureEnum";

export interface GameVersionFeatureValue extends BaseIgdbEntity {
	game?: Game | null;
	gameFeature?: GameVersionFeature | null;
	includedFeature?: GameVersionFeatureValueIncludedFeatureEnum | null;
	note?: string | null;
}