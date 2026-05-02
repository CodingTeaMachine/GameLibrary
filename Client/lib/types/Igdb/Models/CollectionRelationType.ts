// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { CollectionType } from "./CollectionType";

export interface CollectionRelationType extends BaseIgdbEntity {
	name?: string | null;
	description?: string | null;
	allowedChildType?: CollectionType | null;
	allowedParentType?: CollectionType | null;
	updatedAt?: string | null;
}