// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { PlatformFamily } from "./PlatformFamily";
import type { PlatformLogo } from "./PlatformLogo";
import type { PlatformType } from "./PlatformType";
import type { PlatformVersion } from "./PlatformVersion";
import type { PlatformWebsite } from "./PlatformWebsite";

export interface Platform extends BaseIgdbEntity {
	abbreviation?: string | null;
	alternativeName?: string | null;
	generation?: number | null;
	name?: string | null;
	platformLogo?: PlatformLogo | null;
	platformFamily?: PlatformFamily | null;
	slug?: string | null;
	summary?: string | null;
	updatedAt?: string | null;
	url?: string | null;
	versions?: PlatformVersion[] | null;
	websites?: PlatformWebsite[] | null;
	platformType?: PlatformType | null;
}