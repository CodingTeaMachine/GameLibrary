<script setup lang="ts">
import type { LibraryProviderName } from "~/lib/constants/LibraryProvider";
import type { Game } from "~/lib/domain/game/types/Game";
import { api } from "~/lib/Api";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";

const { $i18n } = useNuxtApp();

type Props = {
	libraryProvider: LibraryProviderName
}

const props = defineProps<Props>();

const gameList = ref<Game[]>([]);

const loadLibrary = async () => {
	gameList.value = (await api<ListGameResponse>(`/api/library/${props.libraryProvider}/list`, {method: 'POST'})).Games;
}

onMounted(() => {
	loadLibrary()
})

</script>

<template>
	<ClientOnly>
		<div> Currently on: {{libraryProvider}} </div>
		
		<ul v-for="game in gameList" :key="game.Id">
			<li>{{game.Name}}</li>
		</ul>
	</ClientOnly>
</template>