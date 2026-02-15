import type { SidebarChildItem } from "~/lib/types/ui/Sidebar";
import type { SidebarStorefrontMeta } from "~/lib/types/Library";
import { Routes } from "~/lib/Routes";
import { Storefront } from "~/lib/constants/Storefront";


export const storefrontSidebarMenuOptions: SidebarChildItem<SidebarStorefrontMeta>[] = [
	{
		title: "brands.steam",
		url: Routes.LibrarySteam,
		icon: "fa6-brands-steam-symbol",
		meta: {
			StorefrontId: Storefront.Steam
		},
	}
];
