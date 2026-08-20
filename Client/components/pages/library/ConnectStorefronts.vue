<script setup lang="ts">
import { Button } from "~/components/shadcn/ui/button";
import { Storefront, useSyncSupportedStorefronts } from "~/lib/constants/Storefront";
import { useSteam } from "~/composables/storefrontConnections/useSteam";
import StorefrontIcon from "~/components/custom/misc/StorefrontIcon.vue";
import { useEpicGames } from "~/composables/storefrontConnections/useEpicGames";
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from "~/components/shadcn/ui/dialog";
import EpicGamesLoginCodeDialog
	from "~/components/pages/library/StorefrontConnectionSpecialDialogs/EpicGamesLoginCodeDialog.vue";

const { $i18n } = useNuxtApp();

const isDialogOpen = ref(false);

const supportedStorefronts = useSyncSupportedStorefronts();
const userStore = useUserStore();

const notConnectedStorefronts = supportedStorefronts.filter(storefront => !userStore.userSession!.ConnectedStorefronts.map(x => x.Id).includes(storefront.Id));

const connectStorefront = (storefront: Storefront) => {

	switch (storefront) {
		case Storefront.Steam: {
			useSteam().login();
			break;
		}
		case Storefront.EpicGamesStore: {
			isDialogOpen.value = false;
			useEpicGames().login();
			break;
		}
	}

};


</script>

<template>

	<EpicGamesLoginCodeDialog/>

	<Dialog v-model:open="isDialogOpen">
		<DialogTrigger as-child>
			<slot/>
		</DialogTrigger>

		<DialogContent>
			<DialogHeader>
				<DialogTitle>{{ $i18n.t("pages.library.connect_libraries") }}</DialogTitle>
			</DialogHeader>

			<div v-if="userStore.userSession!.ConnectedStorefronts.length == 0" class="text-center">
				<h2 class="text-xl"> {{ $i18n.t("pages.library.no_libraries_connected") }}</h2>
			</div>


			<div class="flex flex-col gap-2">
				<div class="text-center mb-4"> {{ $i18n.t("pages.library.connect_your_library") }}</div>

				<template v-if="notConnectedStorefronts.length == 0">
					<h3 class="text-center font-bold">{{ $i18n.t("pages.library.all_libraries_connected") }}</h3>
				</template>

				<template v-else>
					<Button v-for="storefront in notConnectedStorefronts" :key="storefront.Id" class="w-2/3 mx-auto"
					        @click="() => connectStorefront(storefront.Id)">
						<StorefrontIcon :StorefrontId="storefront.Id"/>
						{{ storefront.Name }}
					</Button>
				</template>

			</div>
		</DialogContent>
	</Dialog>
</template>