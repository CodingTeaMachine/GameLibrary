// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Cover } from "./Cover";
import type { Game } from "./Game";
import type { Region } from "./Region";

export interface GameLocalization extends BaseIgdbEntity {
	name?: string | null;
	cover?: Cover | null;
	game?: Game | null;
	region?: Region | null;
	updatedAt?: string | null;
}