<script setup lang="ts">
import type { StorefrontName } from "~/lib/constants/Storefront";
import type { GameListResult } from "~/lib/domain/game/types/GameListResult";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { useApi } from "#imports";
import { Button } from "~/components/shadcn/ui/button";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";

const { $i18n, $api } = useNuxtApp();

type Props = {
	storefront: StorefrontName
}

const props = defineProps<Props>();

const {data: gamesFromApi} = useApi<ListGameResponse>(`/api/library/${props.storefront}/list`, {method: 'POST'});

const gameList = computed(() => (gamesFromApi.value as ListGameResponse)?.Games ?? []);

async function syncGames() {
	try {
		await $api(`/api/library/${props.storefront}/sync`, {method: "GET"});
	} catch (error) {
		useGenericErrorHandler().handleError(error);
	}
}

</script>

<template>
	<ClientOnly>
		<div> Currently on: {{ storefront }}</div>
		
		<Button @click="syncGames">
			Sync games
		</Button>
		
		<div>Total: {{gameList.length}}</div>
		
		<ul v-for="game in gameList" :key="game.Id">
			<li>{{game.Id}} {{game.Name}}</li>
		</ul>
	</ClientOnly>
</template>