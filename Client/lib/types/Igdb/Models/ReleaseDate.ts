// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { DateFormat } from "./DateFormat";
import type { Game } from "./Game";
import type { Platform } from "./Platform";
import type { ReleaseDateRegion } from "./ReleaseDateRegion";
import type { ReleaseDateStatus } from "./ReleaseDateStatus";

export interface ReleaseDate extends BaseIgdbEntity {
	date?: string | null;
	game?: Game | null;
	human?: string | null;
	m?: number | null;
	platform?: Platform | null;
	updatedAt?: string | null;
	y?: number | null;
	status?: ReleaseDateStatus | null;
	dateFormat?: DateFormat | null;
	releaseRegion?: ReleaseDateRegion | null;
	d?: number | null;
}