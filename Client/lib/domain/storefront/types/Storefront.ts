import { type LucideIcon } from "lucide-vue-next";

export enum StorefrontSyncType {
	Manual = 0,
	SyncSupported = 1,
}


export interface Storefront {
	Id: number,
	Name: string,
	LibraryType: StorefrontSyncType,
	Icon?: string | LucideIcon
}
