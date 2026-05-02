// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Game } from "./Game";
import type { Platform } from "./Platform";

export interface MultiplayerMode extends BaseIgdbEntity {
	campaigncoop?: boolean | null;
	dropin?: boolean | null;
	game?: Game | null;
	lancoop?: boolean | null;
	offlinecoop?: boolean | null;
	offlinecoopmax?: number | null;
	offlinemax?: number | null;
	onlinecoop?: boolean | null;
	onlinecoopmax?: number | null;
	onlinemax?: number | null;
	platform?: Platform | null;
	splitscreen?: boolean | null;
	splitscreenonline?: boolean | null;
}