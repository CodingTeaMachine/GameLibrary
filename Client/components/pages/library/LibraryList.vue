<script setup lang="ts">
import type { StorefrontName } from "~/lib/constants/Storefront";
import type { Game } from "~/lib/domain/game/types/Game";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { useApi } from "#imports";

const { $i18n } = useNuxtApp();

type Props = {
	storefront: StorefrontName
}

const props = defineProps<Props>();

const gameList = ref<Game[]>([]);

const {data: gamesFromApi} = useApi<ListGameResponse>(`/api/library/${props.storefront}/list`, {method: 'POST'});

watch(gamesFromApi, (newValue: ListGameResponse) => {
	if(newValue == undefined)
		return;

	gameList.value = newValue.Games;
})

</script>

<template>
	<ClientOnly>
		<div> Currently on: {{ storefront }}</div>
		
		<ul v-for="game in gameList" :key="game.Id">
			<li>{{game.Name}}</li>
		</ul>
	</ClientOnly>
</template>