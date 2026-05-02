// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Collection } from "./Collection";
import type { CollectionMembershipType } from "./CollectionMembershipType";
import type { Game } from "./Game";

export interface CollectionMembership extends BaseIgdbEntity {
	game?: Game | null;
	collection?: Collection | null;
	type?: CollectionMembershipType | null;
	updatedAt?: string | null;
}