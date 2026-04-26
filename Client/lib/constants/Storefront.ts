import { z } from "zod";

import { type Storefront as StorefrontType, StorefrontSyncType } from "~/lib/domain/storefront/types/Storefront";


export enum Storefront {
	All = 0,
	Steam = 1,
	GiantBomb = 2,
	Gog = 3,
	Youtube = 4,
	Microsoft = 5,
	Apple = 6,
	Twitch = 7,
	Android = 8,
	Amazon = 9,
	AmazonLuna = 10,
	AmazonAdg = 11,
	EpicGamesStore = 12,
	Oculus = 13,
	Utomik = 14,
	Itchio = 15,
	XboxMarketplace = 16,
	Kartridge = 17,
	PlaystationStore = 18,
	FocusEntertainment = 19,
	XboxGamePassUltimateCloud = 20,
	GameJolt = 21,
	Igdb = 22,
}

export const storefrontIdSchema = z.coerce.number().pipe(z.enum(Storefront));

export const useStorefrontList = (): StorefrontType[] => {
	const { $i18n } = useNuxtApp();

	return [
		{
			Id: Storefront.Steam,
			Name: $i18n.t("library_providers.steam"),
			LibraryType: StorefrontSyncType.SyncSupported,
			Icon: "fa6-brands-steam-symbol"
		},
		{
			Id: Storefront.GiantBomb,
			Name: $i18n.t("library_providers.giant_bomb"),
			LibraryType: StorefrontSyncType.Manual
		},
		{ Id: Storefront.Gog, Name: $i18n.t("library_providers.gog"), LibraryType: StorefrontSyncType.Manual },
		{ Id: Storefront.Youtube, Name: $i18n.t("library_providers.youtube"), LibraryType: StorefrontSyncType.Manual },
		{
			Id: Storefront.Microsoft,
			Name: $i18n.t("library_providers.microsoft"),
			LibraryType: StorefrontSyncType.Manual
		},
		{ Id: Storefront.Apple, Name: $i18n.t("library_providers.apple"), LibraryType: StorefrontSyncType.Manual },
		{ Id: Storefront.Twitch, Name: $i18n.t("library_providers.twitch"), LibraryType: StorefrontSyncType.Manual },
		{ Id: Storefront.Android, Name: $i18n.t("library_providers.android"), LibraryType: StorefrontSyncType.Manual },
		{ Id: Storefront.Amazon, Name: $i18n.t("library_providers.amazon"), LibraryType: StorefrontSyncType.Manual },
		{
			Id: Storefront.AmazonLuna,
			Name: $i18n.t("library_providers.amazon_luna"),
			LibraryType: StorefrontSyncType.Manual
		},
		{
			Id: Storefront.AmazonAdg,
			Name: $i18n.t("library_providers.amazon_adg"),
			LibraryType: StorefrontSyncType.Manual
		},
		{
			Id: Storefront.EpicGamesStore,
			Name: $i18n.t("library_providers.epic_games_store"),
			LibraryType: StorefrontSyncType.Manual
		},
		{ Id: Storefront.Oculus, Name: $i18n.t("library_providers.oculus"), LibraryType: StorefrontSyncType.Manual },
		{ Id: Storefront.Utomik, Name: $i18n.t("library_providers.utomik"), LibraryType: StorefrontSyncType.Manual },
		{ Id: Storefront.Itchio, Name: $i18n.t("library_providers.itchio"), LibraryType: StorefrontSyncType.Manual },
		{
			Id: Storefront.XboxMarketplace,
			Name: $i18n.t("library_providers.xbox_marketplace"),
			LibraryType: StorefrontSyncType.Manual
		},
		{
			Id: Storefront.Kartridge,
			Name: $i18n.t("library_providers.kartridge"),
			LibraryType: StorefrontSyncType.Manual
		},
		{
			Id: Storefront.PlaystationStore,
			Name: $i18n.t("library_providers.playstation_store"),
			LibraryType: StorefrontSyncType.Manual
		},
		{
			Id: Storefront.FocusEntertainment,
			Name: $i18n.t("library_providers.focus_entertainment"),
			LibraryType: StorefrontSyncType.Manual
		},
		{
			Id: Storefront.XboxGamePassUltimateCloud,
			Name: $i18n.t("library_providers.xbox_game_pass_ultimate_cloud"),
			LibraryType: StorefrontSyncType.Manual
		},
		{
			Id: Storefront.GameJolt,
			Name: $i18n.t("library_providers.game_jolt"),
			LibraryType: StorefrontSyncType.Manual
		},
		{ Id: Storefront.Igdb, Name: $i18n.t("library_providers.igdb"), LibraryType: StorefrontSyncType.Manual },
	];
}

export const useSyncSupportedStorefronts = (): StorefrontType[] => {
	return useStorefrontList().filter(storefront => storefront.LibraryType === StorefrontSyncType.SyncSupported);
};


export const getStorefront = (storefrontId: number): StorefrontType | undefined => useStorefrontList().find(x => x.Id === storefrontId);