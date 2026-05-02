// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Company } from "./Company";
import type { GameEngineLogo } from "./GameEngineLogo";
import type { Platform } from "./Platform";

export interface GameEngine extends BaseIgdbEntity {
	companies?: Company[] | null;
	description?: string | null;
	logo?: GameEngineLogo | null;
	name?: string | null;
	platforms?: Platform[] | null;
	slug?: string | null;
	updatedAt?: string | null;
	url?: string | null;
}