<script setup lang="ts">
import { BookAIcon, ChevronRightIcon, HouseIcon, LibraryBigIcon } from "lucide-vue-next";
import { Collapsible, CollapsibleContent, CollapsibleTrigger, } from "@/components/ui/collapsible";
import {
	SidebarGroup,
	SidebarGroupLabel,
	SidebarMenu,
	SidebarMenuAction,
	SidebarMenuButton,
	SidebarMenuItem,
	SidebarMenuSub,
	SidebarMenuSubButton,
	SidebarMenuSubItem,
} from "@/components/ui/sidebar";
import type { SidebarChildItem, SidebarItem } from "~/lib/types/ui/Sidebar";
import { Routes } from "~/lib/Routes";
import { LibraryProvider } from "~/lib/constants/LibraryProvider";
import type { SidebarLibraryProviderMeta } from "~/lib/types/Library";

const { $i18n } = useNuxtApp();

const userStore = useUserStore();

const pages = computed<SidebarItem[]>(() => ([
	{
		title: $i18n.t("page_titles.home"),
		url: Routes.Home,
		icon: HouseIcon,
		isActive: true,
		protected: false
	},
	{
		title: $i18n.t("page_titles.library"),
		url: Routes.Library,
		icon: LibraryBigIcon,
		protected: true,
		children: [
			{
				title: $i18n.t("page_titles.library_subpages.all"),
				url: Routes.LibraryAll,
				icon: BookAIcon,
			},
			...libraryProviderList.value,
		],
	},
]));


const libraryProviders: SidebarChildItem<SidebarLibraryProviderMeta>[] = [
	{
		title: $i18n.t("brands.steam"),
		url: Routes.LibrarySteam,
		icon: "fa6-brands-steam-symbol",
		meta: {
			LibraryProviderName: LibraryProvider.Steam
		},
	}
];

const libraryProviderList = computed(() => {
	const connectedLibraryProviderNames = userStore.userSession?.ConnectedLibraryProviders.map(connectedLibraryProvider => connectedLibraryProvider.name) ?? [];
	return libraryProviders.filter(libraryProvider => connectedLibraryProviderNames.includes(libraryProvider.meta!.LibraryProviderName));
});

</script>

<template>
	<SidebarGroup>
		<SidebarGroupLabel>{{ $i18n.t("utilities.pages") }}</SidebarGroupLabel>
		<SidebarMenu>
			<Collapsible v-for="page in pages" :key="page.title" as-child :default-open="page.isActive">
				<SidebarMenuItem v-if="page.protected === false || (page.protected === true && userStore.isUserDataFetched === true)">
					<SidebarMenuButton as-child :tooltip="page.title">
						<NuxtLink :href="page.url">
							<Icon v-if="typeof page.icon === 'string'" :name="page.icon"/>
							<component v-else :is="page.icon"/>
							<span>{{ page.title }}</span>
						</NuxtLink>
					</SidebarMenuButton>
					<template v-if="page.children?.length">
						<CollapsibleTrigger as-child>
							<SidebarMenuAction class="data-[state=open]:rotate-90">
								<ChevronRightIcon/>
								<span class="sr-only">Toggle</span>
							</SidebarMenuAction>
						</CollapsibleTrigger>
						<CollapsibleContent>
							<SidebarMenuSub>
								<SidebarMenuSubItem v-for="subPage in page.children" :key="subPage.title">
									<SidebarMenuSubButton as-child>
										<NuxtLink :href="subPage.url">
											<Icon v-if="typeof subPage.icon === 'string'" :name="subPage.icon"/>
											<component v-else :is="page.icon"/>
											<span>{{ subPage.title }}</span>
										</NuxtLink>
									</SidebarMenuSubButton>
								</SidebarMenuSubItem>
							</SidebarMenuSub>
						</CollapsibleContent>
					</template>
				</SidebarMenuItem>
			</Collapsible>
		</SidebarMenu>
	</SidebarGroup>
</template>
