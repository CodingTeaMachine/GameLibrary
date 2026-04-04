<script setup lang="ts">

import { CircleQuestionMark } from "lucide-vue-next";

import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { useApi } from "#imports";
import SyncGamesButton from "~/components/pages/library/SyncGamesButton.vue";
import { Storefront } from "~/lib/constants/Storefront";
import { type FilterAndSortInput, sortDirection } from "~/lib/domain/game/types/FilterAndSortInput";
import SortButton from "~/components/pages/library/SortButton.vue";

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
				<div v-for="game in gameList" :key="game.Id" class="flex flex-col gap-2">

					<img
						v-if="game.CoverUrl"
						:src="game.CoverUrl"
						:alt="game.Name"
						class="w-[264px] h-[352px] object-contain bg-stone-800 rounded"
					/>
					<div
						v-else
						class="w-[264px] h-[352px] bg-stone-800 rounded border-dashed border-2 border-stone-600"
					>
						<div class="flex flex-col items-center justify-center h-full">
							<CircleQuestionMark/>
						</div>
					</div>

					<div class="text-center">{{ game.Name }}</div>
				</div>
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