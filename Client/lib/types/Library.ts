import { LibraryProvider as LibraryProviderEnum } from "../constants/LibraryProvider";

export type LibraryProvider = {
	Id: string,
	Name: string,
}

export type SidebarLibraryProviderMeta = {
	LibraryProviderId: LibraryProviderEnum
}