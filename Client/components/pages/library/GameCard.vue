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
	<div class="flex flex-col gap-2">
		<div class="relative w-[264px] h-[352px]">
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

		<div class="text-center">{{ game.Name }}</div>
	</div>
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