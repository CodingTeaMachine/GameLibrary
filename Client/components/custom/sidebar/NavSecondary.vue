<script setup lang="ts">
import { LifeBuoyIcon, SendIcon } from 'lucide-vue-next'

import {
	SidebarGroup,
	SidebarGroupContent,
	SidebarMenu,
	SidebarMenuButton,
	SidebarMenuItem,
} from '@/components/shadcn/ui/sidebar'
import type { SidebarItem } from "~/lib/types/ui/Sidebar";
import { Routes } from "~/lib/Routes";

const { $i18n } = useNuxtApp();

const pages = computed<SidebarItem[]>(() => ([
	{
		title: $i18n.t("page_titles.support"),
		url: Routes.Support,
		icon: LifeBuoyIcon,
		isActive: true,
		protected: false
	},
	{
		title: $i18n.t("page_titles.feedback"),
		url: Routes.Feedback,
		icon: SendIcon,
		protected: false,
	},
]));
</script>

<template>
	<SidebarGroup>
		<SidebarGroupContent>
			<SidebarMenu>
				<SidebarMenuItem v-for="page in pages" :key="page.title">
					<SidebarMenuButton as-child size="sm">
						<NuxtLink :href="page.url">
							<component :is="page.icon"/>
							<span>{{ page.title }}</span>
						</NuxtLink>
					</SidebarMenuButton>
				</SidebarMenuItem>
			</SidebarMenu>
		</SidebarGroupContent>
	</SidebarGroup>
</template>
