<script setup lang="ts">
import { CircleQuestionMark } from "lucide-vue-next";

import type { GameListResult } from "~/lib/domain/game/types/GameListResult";

type Props = {
	game: GameListResult
}

const props = defineProps<Props>();

</script>

<template>
	<div class="flex flex-col gap-2">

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
</template>
