// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { EventNetwork } from "./EventNetwork";

export interface NetworkType extends BaseIgdbEntity {
	name?: string | null;
	eventNetworks?: EventNetwork[] | null;
	updatedAt?: string | null;
}