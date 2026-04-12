<script setup lang="ts">
import { useApi } from "~/composables/useApi";
import type { GetGameResponse } from "~/lib/domain/game/types/GetGameResponse";
import { Routes } from "~/lib/Routes";

const { $i18n } = useNuxtApp();

const route = useRoute();

const gameId = computed(() => Number(route.params.id));

const { data: getGameResponseFromApi, error } = useApi<GetGameResponse>(
	`/api/game/${ gameId.value }`,
	{ method: "GET" }
);

const game = computed(() => (getGameResponseFromApi.value as GetGameResponse)?.Game ?? {});

if (error.value?.statusCode === 404) {
	await navigateTo(Routes.Library);
}
</script>

<template>
	<div>Hello {{ game.Name }}</div>
</template>

<style scoped>

</style>