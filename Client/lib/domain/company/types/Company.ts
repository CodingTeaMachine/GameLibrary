import type { BaseDbEntity } from "~/lib/types/BaseDbEntity";

export type Company = {
	Name: string;
	Slug: string;
} & BaseDbEntity