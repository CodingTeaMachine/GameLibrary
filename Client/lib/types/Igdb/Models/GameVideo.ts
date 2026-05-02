// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Game } from "./Game";

export interface GameVideo extends BaseIgdbEntity {
	game?: Game | null;
	name?: string | null;
	videoId?: string | null;
}