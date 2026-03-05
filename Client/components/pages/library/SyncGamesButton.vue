<script setup lang="ts">

import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuTrigger
} from "~/components/shadcn/ui/dropdown-menu";
import { Button } from "~/components/shadcn/ui/button";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";
import { storefrontSidebarMenuOptions } from "~/lib/constants/pages/Library/StorefrontMenuOptions";
import type { Storefront } from "~/lib/domain/storefront/types/Storefront";
import { Storefront as StorefrontEnum } from "~/lib/constants/Storefront";

const userStore = useUserStore();

//TOD: i18n
const { $i18n, $api } = useNuxtApp();

type Emits = {
	(e: 'reloadList', storefrontId: number): void
}

const emit = defineEmits<Emits>();

async function syncGames(storefrontId: number) {
	try {
		
		const storefront = getStorefrontById(storefrontId);
		
		await $api(`/api/library/${storefront.UrlName}/sync`, {method: "GET"});
		emit('reloadList', storefront.Id);
	} catch (error) {
		useGenericErrorHandler().handleError(error);
	}
}

const libraryProviderList = computed(() => {
	const connectedStorefrontIds = userStore.userSession?.ConnectedStorefronts.map(connectedStorefront => connectedStorefront.Id) ?? [];
	return storefrontSidebarMenuOptions.filter(libraryProvider => connectedStorefrontIds.includes(libraryProvider.meta!.StorefrontId));
});

const getStorefrontById = (StorefrontId: number): Storefront => {
	
	if(StorefrontId === StorefrontEnum.All) {
		return {
			Id: StorefrontEnum.All,
			UrlName: "all",
			Name: "All",
		} as Storefront	
	}
	
	return userStore.userSession!.ConnectedStorefronts
		.find(connectedStorefront => connectedStorefront.Id === StorefrontId)!;
}


</script>

<template>
	<DropdownMenu>
		<DropdownMenuTrigger as-child>
			<Button class="w-fit self-end">
				Sync games
			</Button>
		</DropdownMenuTrigger>
		<DropdownMenuContent>
			
			<DropdownMenuItem @click="syncGames(StorefrontEnum.All)">
				All
			</DropdownMenuItem>
			
			<DropdownMenuItem v-for="connectedStorefront in libraryProviderList" @click="syncGames(connectedStorefront.meta!.StorefrontId)">
				<Icon v-if="typeof connectedStorefront.icon === 'string'" :name="connectedStorefront.icon"/>
				<component v-else :is="connectedStorefront.icon"/>
				{{$i18n.t(connectedStorefront.title)}}
			</DropdownMenuItem>
		</DropdownMenuContent>
	</DropdownMenu>

</template>

<style scoped>

</style>