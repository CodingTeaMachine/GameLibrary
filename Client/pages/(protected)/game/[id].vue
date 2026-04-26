<script setup lang="ts">

import { useApi } from "~/composables/useApi";
import type { GetGameResponse } from "~/lib/domain/game/types/GetGameResponse";
import { Routes } from "~/lib/Routes";
import GameCard from "~/components/pages/viewGame/GameCard.vue";
import GameDetails from "~/components/pages/viewGame/GameDetails.vue";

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
</script>

<template>
	<div class="flex flex-row gap-6 h-full">
		<GameCard :game="game"/>
		<GameDetails :game="game" :ownedOnStorefrontIds="availableStorefrontIds"/>
	</div>
</template>

<style scoped>

</style>