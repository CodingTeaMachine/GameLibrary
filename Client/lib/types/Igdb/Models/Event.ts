// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { EventLogo } from "./EventLogo";
import type { EventNetwork } from "./EventNetwork";
import type { Game } from "./Game";
import type { GameVideo } from "./GameVideo";

export interface Event extends BaseIgdbEntity {
	name?: string | null;
	description?: string | null;
	slug?: string | null;
	eventLogo?: EventLogo | null;
	startTime?: string | null;
	timeZone?: string | null;
	endTime?: string | null;
	liveStreamUrl?: string | null;
	games?: Game[] | null;
	videos?: GameVideo[] | null;
	eventNetworks?: EventNetwork[] | null;
	updatedAt?: string | null;
}