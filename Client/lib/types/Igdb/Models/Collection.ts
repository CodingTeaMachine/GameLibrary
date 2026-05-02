// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { CollectionRelation } from "./CollectionRelation";
import type { CollectionType } from "./CollectionType";
import type { Game } from "./Game";

export interface Collection extends BaseIgdbEntity {
	games?: Game[] | null;
	name?: string | null;
	slug?: string | null;
	updatedAt?: string | null;
	url?: string | null;
	type?: CollectionType | null;
	asParentRelations?: CollectionRelation[] | null;
	asChildRelations?: CollectionRelation[] | null;
}