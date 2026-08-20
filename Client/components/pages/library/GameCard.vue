<script setup lang="ts">
import { CircleQuestionMark } from "lucide-vue-next";

import type { GameListResult } from "~/lib/domain/game/types/GameListResult";
import GameCardStorefrontIconList from "~/components/pages/library/GameCardStorefrontIconList.vue";

type Props = {
	game: GameListResult,
	imageWidth: number,
	imageHeight: number,
}

const props = defineProps<Props>();

const imageStyle = computed(() => ({ width: `${ props.imageWidth }px`, height: `${ props.imageHeight }px` }));

</script>

<template>
	<RouterLink
		v-memo="[game.Id, imageWidth, imageHeight]"
		:to="{name: 'game-id', params: {id: game.Id}}"
		class="flex flex-col items-center gap-2 rounded hover:bg-secondary duration-100 py-3"
	>
		<div class="relative" :style="imageStyle">
			<img
				v-if="game.CoverUrl"
				:src="game.CoverUrl"
				:alt="game.Name"
				:width="imageWidth"
				:height="imageHeight"
				loading="eager"
				decoding="async"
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