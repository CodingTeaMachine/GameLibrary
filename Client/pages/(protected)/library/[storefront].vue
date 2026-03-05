<script setup lang="ts">

import NoConnectedStorefronts from "~/components/pages/library/NoConnectedStorefronts.vue";
import LibraryList from "~/components/pages/library/LibraryList.vue";
import type { StorefrontName } from "~/lib/constants/Storefront";
import { Button } from "~/components/shadcn/ui/button";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";
import { EventType, LibraryEventBus } from "~/lib/events/LibraryEventBus";
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuTrigger
} from "~/components/shadcn/ui/dropdown-menu";
import { storefrontSidebarMenuOptions } from "~/lib/constants/pages/Library/StorefrontMenuOptions";

definePageMeta({
	middleware: ['library-type', 'auth']
})

const route = useRoute();

//TOD: i18n
const { $i18n } = useNuxtApp();

const storefront = computed(() => route.params.storefront as StorefrontName);
const userStore = useUserStore();

</script>

<template>
	<NoConnectedStorefronts v-if="userStore.userSession!.ConnectedStorefronts.length === 0"/>
	<div v-else >
		<LibraryList :storefront="storefront"/>
	</div>
</template>