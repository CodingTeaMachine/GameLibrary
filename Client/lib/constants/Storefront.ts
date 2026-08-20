import { z } from "zod";

import { type Storefront as StorefrontType, StorefrontSyncType } from "~/lib/domain/storefront/types/Storefront";
import IconSteam from "~icons/fa6-brands/steam-symbol";
import IconEpicGames from "~icons/simple-icons/epicgames";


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

export const storefrontList: StorefrontType[] = [
	// Sync supported
	{ Id: Storefront.Steam, Name: "Steam", LibraryType: StorefrontSyncType.SyncSupported, Icon: IconSteam },
	{
		Id: Storefront.EpicGamesStore,
		Name: "Epic Games Store",
		LibraryType: StorefrontSyncType.SyncSupported,
		Icon: IconEpicGames
	},

	// Manual
	{ Id: Storefront.GiantBomb, Name: "GiantBomb", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Gog, Name: "GOG", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Youtube, Name: "Youtube", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Microsoft, Name: "Microsoft Store", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Apple, Name: "Apple", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Twitch, Name: "Twitch", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Android, Name: "Android", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Amazon, Name: "Amazon", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.AmazonLuna, Name: "Amazon Luna", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.AmazonAdg, Name: "Amazon ADG", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Oculus, Name: "Oculus", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Utomik, Name: "Utomik", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Itchio, Name: "Itchio", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.XboxMarketplace, Name: "Xbox Marketplace", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Kartridge, Name: "Kartridge", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.PlaystationStore, Name: "Playstation Store", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.FocusEntertainment, Name: "Focus Entertainment", LibraryType: StorefrontSyncType.Manual },
	{
		Id: Storefront.XboxGamePassUltimateCloud,
		Name: "Xbox Game Pass Ultimate Cloud",
		LibraryType: StorefrontSyncType.Manual
	},
	{ Id: Storefront.GameJolt, Name: "GameJolt", LibraryType: StorefrontSyncType.Manual },
	{ Id: Storefront.Igdb, Name: "IGDB", LibraryType: StorefrontSyncType.Manual },
];


let cachedStorefrontMap: Map<number, StorefrontType> | null = null;

export const useSyncSupportedStorefronts = (): StorefrontType[] => {
	return storefrontList.filter(storefront => storefront.LibraryType === StorefrontSyncType.SyncSupported);
};

export const getStorefront = (storefrontId: number): StorefrontType | undefined => {
	cachedStorefrontMap ??= new Map(storefrontList.map(s => [s.Id, s]));

	return cachedStorefrontMap.get(storefrontId);
};