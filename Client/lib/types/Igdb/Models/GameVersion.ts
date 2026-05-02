// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Game } from "./Game";
import type { GameVersionFeature } from "./GameVersionFeature";

export interface GameVersion extends BaseIgdbEntity {
	features?: GameVersionFeature[] | null;
	game?: Game | null;
	games?: Game[] | null;
	updatedAt?: string | null;
	url?: string | null;
}