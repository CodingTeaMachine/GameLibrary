<script setup lang="ts">
import AppSidebar from "@/components/custom/sidebar/AppSidebar.vue";

import { Separator } from "@/components/ui/separator";
import {
	SidebarInset,
	SidebarProvider,
	SidebarTrigger,
} from "@/components/ui/sidebar";
import Breadcrumbs from "~/components/custom/breadcrumbs/Breadcrumbs.vue";
import { setupZodValidationLocaleClient } from "~/lib/ZodHelpers";
import { setTranslator } from "~/server/utils/I18n";
import "vue-sonner/style.css";
import { CookieNames } from "~/lib/constants/CookieNames";
import { useUserStore } from "~/stores/UserStore";

const userStore = useUserStore();

const { $i18n } = useNuxtApp();

setTranslator($i18n.t);
setupZodValidationLocaleClient($i18n.t);

onMounted(async () => {
	const accessToken = useCookie(CookieNames.AccessToken);
	

	if (accessToken.value === undefined) {
		await userStore.refresh();
	}

	if (userStore.isUserDataFetched === false) {
		await userStore.fetchUser();
	}
	
});


</script>

<template>
	<SidebarProvider>
		<AppSidebar/>

		<SidebarInset>
			<header class="flex h-16 shrink-0 items-center gap-2">
				<div class="flex items-center gap-2 px-4">
					<SidebarTrigger class="-ml-1"/>
					<Separator orientation="vertical" class="mr-2 data-[orientation=vertical]:h-4"/>
					<Breadcrumbs/>
				</div>
			</header>

			<div class="min-h-[calc(100svh-5rem)]">
				<NuxtPage/>
			</div>
		</SidebarInset>
	</SidebarProvider>
</template>
