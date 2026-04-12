<script setup lang="ts">
import { CircleQuestionMark } from "lucide-vue-next";

import type { GameListResult } from "~/lib/domain/game/types/GameListResult";
import GameCardStorefrontIconList from "~/components/pages/library/GameCardStorefrontIconList.vue";

type Props = {
	game: GameListResult
}

const props = defineProps<Props>();

</script>

<template>
	<RouterLink :to="{name: 'game-id', params: {id: game.Id}}"
	            class="flex flex-col items-center gap-2 rounded hover:bg-secondary duration-100 py-3">
		<div class="relative w-[238px] h-[317px]">
			<img
				v-if="game.CoverUrl"
				:src="game.CoverUrl"
				:alt="game.Name"
				class="w-full h-full object-contain bg-stone-800 rounded"
			/>

			<div
				v-else
				class="w-full h-full bg-stone-800 rounded border-dashed border-2 border-stone-600"
			>
				<div class="flex flex-col items-center justify-center h-full">
					<CircleQuestionMark/>
				</div>
			</div>

			<div class="relative bottom-6 left-1 flex gap-1">
				<GameCardStorefrontIconList :StorefrontIdList="game.StorefrontIdList"/>
			</div>
		</div>

		<div>{{ game.Name }}</div>
	</RouterLink>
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