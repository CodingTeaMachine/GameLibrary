// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { CharacterGender } from "./CharacterGender";
import type { CharacterMugShot } from "./CharacterMugShot";
import type { CharacterSpecie } from "./CharacterSpecie";
import type { Game } from "./Game";

export interface Character extends BaseIgdbEntity {
	akas?: string[] | null;
	countryName?: string | null;
	description?: string | null;
	games?: Game[] | null;
	mugShot?: CharacterMugShot | null;
	name?: string | null;
	slug?: string | null;
	updatedAt?: string | null;
	url?: string | null;
	characterGender?: CharacterGender | null;
	characterSpecies?: CharacterSpecie | null;
}