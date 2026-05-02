// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { DateFormat } from "./DateFormat";
import type { PlatformVersion } from "./PlatformVersion";
import type { ReleaseDateRegion } from "./ReleaseDateRegion";

export interface PlatformVersionReleaseDate extends BaseIgdbEntity {
	date?: string | null;
	human?: string | null;
	m?: number | null;
	platformVersion?: PlatformVersion | null;
	updatedAt?: string | null;
	y?: number | null;
	dateFormat?: DateFormat | null;
	releaseRegion?: ReleaseDateRegion | null;
}