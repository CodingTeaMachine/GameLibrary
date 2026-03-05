<script setup lang="ts">
import { Storefront, type StorefrontName } from "~/lib/constants/Storefront";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { useApi } from "#imports";
import SyncGamesButton from "~/components/pages/library/SyncGamesButton.vue";
import { storefrontSidebarMenuOptions } from "~/lib/constants/pages/Library/StorefrontMenuOptions";

//TOD: i18n
const { $i18n } = useNuxtApp();

type Props = {
	storefront: StorefrontName
}

const props = defineProps<Props>();

const {
	data: gamesFromApi,
	refresh: refreshGameList
} = useApi<ListGameResponse>(`/api/library/${ props.storefront }/list`, { method: "POST" });

const gameList = computed(() => (gamesFromApi.value as ListGameResponse)?.Games ?? []);

const currentStorefrontPage = computed(() => storefrontSidebarMenuOptions.find(s => s.url.endsWith(props.storefront)) ?? { meta: { StorefrontId: Storefront.All }});

const reloadGameList = (storefrontId: number) => {
	if(currentStorefrontPage.value.meta!.StorefrontId === storefrontId ) {
		refreshGameList();
	}
};

</script>

<template>
	<ClientOnly>
		
		<div class="flex flex-col gap-4">
			
			<SyncGamesButton @reloadList="reloadGameList"/>
			
			<div>Total: {{ gameList.length }}</div>

			<ul v-for="game in gameList" :key="game.Id">
				<li>{{ game.Id }} {{ game.Name }}</li>
			</ul>
		</div>
		

	</ClientOnly>
</template>