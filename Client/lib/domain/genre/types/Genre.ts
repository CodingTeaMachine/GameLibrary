import type { BaseIgdbEntity } from "~/lib/types/BaseIgdbEntity";


export type Genre = {
	Name: string,
	Slug: string,
} & BaseIgdbEntity;