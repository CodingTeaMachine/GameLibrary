// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Collection } from "./Collection";
import type { CollectionRelationType } from "./CollectionRelationType";

export interface CollectionRelation extends BaseIgdbEntity {
	childCollection?: Collection | null;
	parentCollection?: Collection | null;
	type?: CollectionRelationType | null;
	updatedAt?: string | null;
}