<script setup lang="ts">

import { useApi } from "~/composables/useApi";
import type { GetGameResponse } from "~/lib/domain/game/types/GetGameResponse";
import { RouteNames, Routes } from "~/lib/Routes";
import GameCard from "~/components/pages/viewGame/GameCard.vue";
import GameDetails from "~/components/pages/viewGame/GameDetails.vue";
import { useBreadcrumbStore } from "~/stores/BreadcrumbStore";

const breadcrumbStore = useBreadcrumbStore();

const { $i18n } = useNuxtApp();

const route = useRoute();

const gameId = computed(() => Number(route.params.id));

const { data: getGameResponseFromApi, error } = useApi<GetGameResponse>(
	`/api/game/${ gameId.value }`,
	{ method: "GET" }
);

const game = computed(() => (getGameResponseFromApi.value as GetGameResponse)?.Game ?? {});
const availableStorefrontIds = computed(() => (getGameResponseFromApi.value as GetGameResponse)?.OwnedOnStorefronts ?? {});

if (error.value?.statusCode === 404) {
	await navigateTo(Routes.Library);
}

watch(game, (newGame) => {
	if (!newGame.Name) return;

	breadcrumbStore.setBreadcrumbs([
		{ label: $i18n.t(RouteNames.library.translationKey), link: Routes.Library },
		{ label: newGame.Name, link: route.path },
	]);
}, { immediate: true });

</script>

<template>
	<div class="flex flex-row gap-6 h-full">
		<GameCard :game="game"/>
		<GameDetails :game="game" :ownedOnStorefrontIds="availableStorefrontIds"/>
	</div>
</template>

<style scoped>

</style>