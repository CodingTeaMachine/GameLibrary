// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { ExternalGameSource } from "./ExternalGameSource";
import type { Game } from "./Game";
import type { GameReleaseFormat } from "./GameReleaseFormat";
import type { Platform } from "./Platform";

export interface ExternalGame extends BaseIgdbEntity {
	game?: Game | null;
	name?: string | null;
	uid?: string | null;
	updatedAt?: string | null;
	url?: string | null;
	year?: number | null;
	platform?: Platform | null;
	countries?: number[] | null;
	externalGameSource?: ExternalGameSource | null;
	gameReleaseFormat?: GameReleaseFormat | null;
}