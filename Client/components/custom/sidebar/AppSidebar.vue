<script setup lang="ts">
import NavMain from './NavMain.vue'
import NavSecondary from './NavSecondary.vue'
import NavUser from './NavUser.vue'
import {
	Sidebar,
	SidebarContent,
	SidebarFooter,
	SidebarHeader,
	SidebarMenu,
	SidebarMenuItem,
	type SidebarProps,
} from '@/components/shadcn/ui/sidebar'
import ThemeSwitcher from "~/components/custom/sidebar/ThemeSwitcher.vue";
import LanguageSwitcher from "~/components/custom/sidebar/LanguageSwitcher.vue";
import { Routes } from "~/lib/Routes";
import { Button } from "~/components/shadcn/ui/button";
import SidebarAppBadge from "~/components/custom/sidebar/SidebarAppBadge.vue";
import { useUserStore } from "~/stores/UserStore";

const props = withDefaults(defineProps<SidebarProps>(), {
	variant: 'inset',
})

const { $i18n } = useNuxtApp();
const userStore = useUserStore();

</script>

<template>
	<Sidebar v-bind="props">

		<SidebarHeader>
			<SidebarMenu>
				<SidebarMenuItem>
					<SidebarAppBadge/>
				</SidebarMenuItem>
			</SidebarMenu>
		</SidebarHeader>

		<SidebarContent>
			<NavMain/>
			<NavSecondary class="mt-auto"/>

			<div class="grid grid-cols-2 gap-3">
				<ThemeSwitcher/>
				<LanguageSwitcher/>
			</div>
		</SidebarContent>

		<SidebarFooter>
			<NavUser v-if="userStore.isUserDataFetched === true"/>
			<NuxtLink v-else :to="Routes.Login">
				<Button class="w-full">{{$i18n.t("common.phrases.login")}}</Button>
			</NuxtLink>
		</SidebarFooter>

	</Sidebar>
</template>
