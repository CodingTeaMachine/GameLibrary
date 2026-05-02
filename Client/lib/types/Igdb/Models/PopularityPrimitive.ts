// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { ExternalGameSource } from "./ExternalGameSource";
import type { PopularityType } from "./PopularityType";

export interface PopularityPrimitive extends BaseIgdbEntity {
	gameId?: number | null;
	popularityType?: PopularityType | null;
	value?: number | null;
	calculatedAt?: string | null;
	updatedAt?: string | null;
	externalPopularitySource?: ExternalGameSource | null;
}