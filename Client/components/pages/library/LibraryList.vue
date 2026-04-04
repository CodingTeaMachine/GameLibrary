<script setup lang="ts">

import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { useApi } from "#imports";
import SyncGamesButton from "~/components/pages/library/SyncGamesButton.vue";
import { Storefront } from "~/lib/constants/Storefront";
import { type FilterAndSortInput, sortDirection } from "~/lib/domain/game/types/FilterAndSortInput";
import SortButton from "~/components/pages/library/SortButton.vue";
import GameCard from "~/components/pages/library/GameCard.vue";

//TOD: i18n
const { $i18n } = useNuxtApp();


const filterAndSort = ref<FilterAndSortInput>({
	filters: [],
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
				<div class="sorting and filter">
					<SortButton v-model="filterAndSort.sort"/>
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

.cover-image-placeholder,
.cover-image {
	width: 264px;
	height: 352px;
	flex-shrink: 0;
	object-fit: scale-down;
}

</style>