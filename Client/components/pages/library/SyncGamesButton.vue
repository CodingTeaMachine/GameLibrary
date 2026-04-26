<script setup lang="ts">
import { RefreshCw } from "lucide-vue-next";
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuTrigger
} from "~/components/shadcn/ui/dropdown-menu";
import { Button } from "~/components/shadcn/ui/button";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";
import { Storefront as StorefrontEnum, useSyncSupportedStorefronts } from "~/lib/constants/Storefront";
import SyncGameProgressDialog from "~/components/pages/library/SyncGameProgressDialog.vue";
import StorefrontIcon from "~/components/custom/misc/StorefrontIcon.vue";

const userStore = useUserStore();

const { $i18n, $api } = useNuxtApp();

const supportedStorefronts = useSyncSupportedStorefronts();
const supportedStorefrontNames = computed<{[key: number]: string}>(() => {
	const result: {[key: number]: string} = {};

	supportedStorefronts.forEach(storefront => 
		result[storefront.Id] = storefront.Name
	);
	
	return result;
})

type Emits = {
	(e: 'reloadList'): void
}

const emit = defineEmits<Emits>();

const syncRunning = ref(false);

async function syncGames(storefrontId: number) {
	try {
		syncRunning.value = true;
		await $api(`/api/library/sync`, {method: "POST", body: {StorefrontId: storefrontId}});
		emit('reloadList');
	} catch (error) {
		useGenericErrorHandler().handleError(error);
	} finally {
		syncRunning.value = false;
	}
}

const userConnectedStorefronts = computed(() => userStore.userSession!.ConnectedStorefronts);

</script>

<template>
	
	<SyncGameProgressDialog :open="syncRunning"/>
	
	
	<DropdownMenu>
		<DropdownMenuTrigger as-child>
			<Button class="w-fit">
				<RefreshCw/>
				{{$i18n.t("pages.library.sync_games")}}
			</Button>
		</DropdownMenuTrigger>
		<DropdownMenuContent>
			
			<DropdownMenuItem @click="() => syncGames(StorefrontEnum.All)">
				<RefreshCw/>
				{{$i18n.t("library_providers.all")}}
			</DropdownMenuItem>

			<DropdownMenuItem v-for="connectedStorefront in userConnectedStorefronts"
			                  @click="syncGames(connectedStorefront.Id)">

				<StorefrontIcon :StorefrontId="connectedStorefront.Id"/>

				{{ connectedStorefront.Name }}
			</DropdownMenuItem>
		</DropdownMenuContent>
	</DropdownMenu>

</template>

<style scoped>

</style>