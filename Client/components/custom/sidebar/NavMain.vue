<script setup lang="ts">
import { BookAIcon, ChevronRightIcon, HouseIcon, LibraryBigIcon } from "lucide-vue-next";
import { Collapsible, CollapsibleContent, CollapsibleTrigger, } from "@/components/shadcn/ui/collapsible";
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
} from "@/components/shadcn/ui/sidebar";
import type { SidebarItem } from "~/lib/types/ui/Sidebar";
import { Routes } from "~/lib/Routes";
import { libraryProviders } from "~/lib/constants/pages/Library/LibraryProviders";

const { $i18n } = useNuxtApp();

const userStore = useUserStore();

const pages = computed<SidebarItem[]>(() => ([
	{
		title: "page_titles.home",
		url: Routes.Home,
		icon: HouseIcon,
		isActive: true,
		protected: false
	},
	{
		title: "page_titles.library",
		url: Routes.Library,
		icon: LibraryBigIcon,
		protected: true,
		children: [
			{
				title: "page_titles.library_subpages.all",
				url: Routes.LibraryAll,
				icon: BookAIcon,
			},
			...libraryProviderList.value,
		],
	},
]));

const libraryProviderList = computed(() => {
	const connectedLibraryProviderIds = userStore.userSession?.ConnectedLibraryProviders.map(connectedLibraryProvider => connectedLibraryProvider.Id) ?? [];
	return libraryProviders.filter(libraryProvider => connectedLibraryProviderIds.includes(libraryProvider.meta!.LibraryProviderId));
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
							<span>{{ $i18n.t(page.title) }}</span>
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
											<span>{{ $i18n.t(subPage.title) }}</span>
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
