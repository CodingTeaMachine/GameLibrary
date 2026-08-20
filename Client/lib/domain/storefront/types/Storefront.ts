import { type LucideIcon } from "lucide-vue-next";
import { type Component } from "vue";

export enum StorefrontSyncType {
	Manual = 0,
	SyncSupported = 1,
}


export interface Storefront {
	Id: number,
	Name: string,
	LibraryType: StorefrontSyncType,
	Icon?: LucideIcon | Component
}
