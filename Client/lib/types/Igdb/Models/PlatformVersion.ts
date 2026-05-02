// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { PlatformLogo } from "./PlatformLogo";
import type { PlatformVersionCompany } from "./PlatformVersionCompany";
import type { PlatformVersionReleaseDate } from "./PlatformVersionReleaseDate";

export interface PlatformVersion extends BaseIgdbEntity {
	companies?: PlatformVersionCompany[] | null;
	connectivity?: string | null;
	cpu?: string | null;
	graphics?: string | null;
	mainManufacturer?: PlatformVersionCompany | null;
	media?: string | null;
	memory?: string | null;
	name?: string | null;
	os?: string | null;
	output?: string | null;
	platformLogo?: PlatformLogo | null;
	platformVersionReleaseDates?: PlatformVersionReleaseDate[] | null;
	resolutions?: string | null;
	slug?: string | null;
	sound?: string | null;
	storage?: string | null;
	summary?: string | null;
	url?: string | null;
}