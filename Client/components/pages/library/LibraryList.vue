<script setup lang="ts">

import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { useApi } from "#imports";
import SyncGamesButton from "~/components/pages/library/SyncGamesButton.vue";
import { Storefront } from "~/lib/constants/Storefront";
import { type FilterAndSortInput, sortDirection } from "~/lib/domain/game/types/FilterAndSortInput";
import SortButton from "~/components/pages/library/SortButton.vue";
import GameCard from "~/components/pages/library/GameCard.vue";
import StorefrontFitlerButton from "~/components/pages/library/StorefrontFitlerButton.vue";

//TOD: i18n
const { $i18n } = useNuxtApp();


const filterAndSort = ref<FilterAndSortInput>({
	filters: [
		{
			field: "StorefrontId",
			value: [] as number[],
		}
	],
	sort: {
		field: "Name",
		direction: sortDirection.Ascending
	}
});

const {
	data: gamesFromApi,
	refresh: refreshGameList
} = useApi<ListGameResponse>("/api/library/list", { method: "POST", body: { StorefrontId: Storefront.All, filterAndSort } });

const gameList = computed(() => (gamesFromApi.value as ListGameResponse)?.Games ?? []);


const reloadGameList = () => {
	refreshGameList();
};

</script>

<template>
	<ClientOnly>
		<div class="flex flex-col gap-4">

			<div class="flex flex-row w-full justify-between">
				<div id="sorting-and-filter" class="flex flex-row gap-2">
					<SortButton v-model="filterAndSort.sort"/>
					<StorefrontFitlerButton v-model="filterAndSort.filters[0]!.value as number[]"/>
				</div>

				<div id="search-bar">

				</div>

				<div id="sync-button">
					<SyncGamesButton @reloadList="reloadGameList"/>
				</div>
			</div>


			<div>Total: {{ gameList.length }}</div>

			<div class="grid gap-4 justify-center" style="grid-template-columns: repeat(auto-fill, 264px)">
				<template v-for="game in gameList" :key="game.Id">
					<GameCard :game/>
				</template>
			</div>
		</div>
	</ClientOnly>
</template>

<style scoped>

</style>