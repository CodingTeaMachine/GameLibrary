import type { SidebarChildItem } from "~/lib/types/ui/Sidebar";
import type { SidebarLibraryProviderMeta } from "~/lib/types/Library";
import { Routes } from "~/lib/Routes";
import { LibraryProvider } from "~/lib/constants/LibraryProvider";


export const libraryProviders: SidebarChildItem<SidebarLibraryProviderMeta>[] = [
	{
		title: "brands.steam",
		url: Routes.LibrarySteam,
		icon: "fa6-brands-steam-symbol",
		meta: {
			LibraryProviderName: LibraryProvider.Steam
		},
	}
];
