// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Game } from "./Game";
import type { WebsiteType } from "./WebsiteType";

export interface Website extends BaseIgdbEntity {
	game?: Game | null;
	trusted?: boolean | null;
	url?: string | null;
	type?: WebsiteType | null;
}