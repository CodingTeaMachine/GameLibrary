import type { ISODateString } from "~/lib/types/Date";
import type { BaseDbEntity } from "~/lib/types/BaseDbEntity";
import type { Company } from "~/lib/domain/company/types/Company";
import type { Genre } from "~/lib/domain/genre/types/Genre";

export type GetGameResponse = {
	Game: GameViewDto,
	OwnedOnStorefronts: number[],
}

export type GameViewDto = {
	Name: string,
	CoverUrl: string | null,
	Summary: string | null,
	AvailableStorefrontIds: number[],

	// META
	ReleaseDate: ISODateString | null,
	Publishers: Company[],
	Developers: Company[],
	Genres: Genre[],
} & BaseDbEntity