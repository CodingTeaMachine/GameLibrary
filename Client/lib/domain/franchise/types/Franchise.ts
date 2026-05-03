import type { BaseDbEntity } from "~/lib/types/BaseDbEntity";

export type Franchise = {
	Name: string;
	Slug: string;
} & BaseDbEntity;