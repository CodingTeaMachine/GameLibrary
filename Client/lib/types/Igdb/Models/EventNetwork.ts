// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Event } from "./Event";
import type { NetworkType } from "./NetworkType";

export interface EventNetwork extends BaseIgdbEntity {
	event?: Event | null;
	url?: string | null;
	networkType?: NetworkType | null;
	updatedAt?: string | null;
}