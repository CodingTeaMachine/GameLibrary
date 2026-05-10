import type { ISODateString } from "~/lib/types/Date";
import type { BaseDbEntity } from "~/lib/types/BaseDbEntity";
import type { Company } from "~/lib/domain/company/types/Company";
import type { Genre } from "~/lib/domain/genre/types/Genre";
import type { Franchise } from "~/lib/domain/franchise/types/Franchise";
import type { LanguageSupportType } from "~/lib/domain/languageSupportType/types/LanguageSupportType";
import type { Theme } from "~/lib/domain/theme/types/Theme";
import type { AgeRating } from "~/lib/domain/ageRating/types/AgeRating";
import type { Website } from "~/lib/domain/website/types/Website";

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
	Franchise: Franchise | null,
	Publishers: Company[],
	Developers: Company[],
	Genres: Genre[],
	Themes: Theme[],
	LanguageSupports: Record<number, LanguageSupportType[]>
	AgeRatings: AgeRating[],
	Websites: Website[]
} & BaseDbEntity