<script setup lang="ts">
import { RefreshCw } from 'lucide-vue-next'
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuTrigger
} from "~/components/shadcn/ui/dropdown-menu";
import { Button } from "~/components/shadcn/ui/button";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";
import {
	Storefront as StorefrontEnum,
	StorefrontIcons,
	useSupportedStorefronts
} from "~/lib/constants/Storefront";
import SyncGameProgressDialog from "~/components/pages/library/SyncGameProgressDialog.vue";

const userStore = useUserStore();

const { $i18n, $api } = useNuxtApp();

const supportedStorefronts = useSupportedStorefronts();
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

</script>

<template>
	
	<SyncGameProgressDialog :open="syncRunning"/>
	
	
	<DropdownMenu>
		<DropdownMenuTrigger as-child>
			<Button class="w-fit self-end">
				<RefreshCw/>
				{{$i18n.t("pages.library.sync_games")}}
			</Button>
		</DropdownMenuTrigger>
		<DropdownMenuContent>
			
			<DropdownMenuItem @click="() => syncGames(StorefrontEnum.All)">
				<RefreshCw/>
				{{$i18n.t("library_providers.all")}}
			</DropdownMenuItem>
			
			<DropdownMenuItem v-for="connectedStorefront in userStore.userSession!.ConnectedStorefronts" @click="syncGames(connectedStorefront.Id)">
				
				<template v-if="connectedStorefront.Id in StorefrontIcons">
					<Icon v-if="typeof StorefrontIcons[connectedStorefront.Id] === 'string'" :name="StorefrontIcons[connectedStorefront.Id] as string"/>
					<component v-else :is="StorefrontIcons[connectedStorefront.Id]"/>
				</template>

				{{supportedStorefrontNames[connectedStorefront.Id]!}}
			</DropdownMenuItem>
		</DropdownMenuContent>
	</DropdownMenu>

</template>

<style scoped>

</style>