<script setup lang="ts">
import { ChevronRightIcon, HouseIcon, LibraryBigIcon, BookAIcon } from 'lucide-vue-next'
import {
	Collapsible,
	CollapsibleContent,
	CollapsibleTrigger,
} from '@/components/ui/collapsible'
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
} from '@/components/ui/sidebar'
import type { SidebarItem } from "~/lib/types/ui/Sidebar";
import { Routes } from "~/lib/Routes";

const { $i18n } = useNuxtApp();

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
			{
				title: $i18n.t("brands.steam"),
				url: Routes.LibrarySteam,
				icon: "fa6-brands-steam-symbol",
				meta: {
					LibraryProviderName: "Steam",
				},
			},
		],
	},
]));


</script>

<template>
	<SidebarGroup>
		<SidebarGroupLabel>{{ $i18n.t("utilities.pages") }}</SidebarGroupLabel>
		<SidebarMenu>
			<Collapsible v-for="page in pages" :key="page.title" as-child :default-open="page.isActive">
				<SidebarMenuItem>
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
