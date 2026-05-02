// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Game } from "./Game";

export interface Franchise extends BaseIgdbEntity {
	games?: Game[] | null;
	name?: string | null;
	slug?: string | null;
	updatedAt?: string | null;
	url?: string | null;
}