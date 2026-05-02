// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { CollectionType } from "./CollectionType";

export interface CollectionMembershipType extends BaseIgdbEntity {
	name?: string | null;
	description?: string | null;
	allowedCollectionType?: CollectionType | null;
	updatedAt?: string | null;
}