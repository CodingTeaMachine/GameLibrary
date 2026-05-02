// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { ExternalGameSource } from "./ExternalGameSource";

export interface PopularityType extends BaseIgdbEntity {
	name?: string | null;
	updatedAt?: string | null;
	externalPopularitySource?: ExternalGameSource | null;
}