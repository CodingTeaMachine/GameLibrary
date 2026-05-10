import type { BaseDbEntity } from "~/lib/types/BaseDbEntity";
import type { WebsiteType } from "~/lib/types/Igdb/Models";

export type Website = {
	Url: string,
	Trusted: boolean,
	Type: WebsiteType
} & BaseDbEntity