<script setup lang="ts">

import { type FilterAndSortInput, sortDirection } from "~/lib/domain/game/types/FilterAndSortInput";
import { FilterOperator } from "~/lib/helpers/FilterOperator";
import { useApi } from "~/composables/useApi";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { Storefront } from "~/lib/constants/Storefront";
import GameCard from "~/components/pages/library/GameCard.vue";
import SyncGamesButton from "~/components/pages/library/SyncGamesButton.vue";
import StorefrontFitlerButton from "~/components/pages/library/StorefrontFitlerButton.vue";
import SearchBar from "~/components/pages/library/SearchBar.vue";
import SortButton from "~/components/pages/library/SortButton.vue";


definePageMeta({
	middleware: ['auth']
})
//TOD: i18n
const { $i18n } = useNuxtApp();

const filterAndSort = ref<FilterAndSortInput>({
	Filters: [
		{
			Field: "StorefrontId",
			Value: [] as number[],
		},
		{
			Field: "Game.Name",
			Value: "" as string,
			Operator: FilterOperator.ContainsInsensitive
		}
	],
	Sort: {
		Field: "Name",
		Direction: sortDirection.Ascending
	}
});

const {
	data: gamesFromApi,
	refresh: refreshGameList
} = useApi<ListGameResponse>("/api/library/list", {
	method: "POST",
	body: { StorefrontId: Storefront.All, FilterAndSort: filterAndSort }
});

const gameList = computed(() => (gamesFromApi.value as ListGameResponse)?.Games ?? []);


const reloadGameList = () => {
	refreshGameList();
};


</script>

<template>
	<ClientOnly>
		<div class="flex flex-col gap-4 mt-8">

			<div class="grid grid-cols-3 gap-4">
				<div id="sorting-and-filter" class="flex flex-row gap-2 justify-self-start">
					<SortButton v-model="filterAndSort.Sort"/>
					<StorefrontFitlerButton v-model="filterAndSort.Filters[0]!.Value as number[]"/>
				</div>

				<div id="search-bar" class="justify-self-center">
					<SearchBar v-model="filterAndSort.Filters[1]!.Value as string"/>
				</div>

				<div id="sync-button" class="justify-self-end">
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