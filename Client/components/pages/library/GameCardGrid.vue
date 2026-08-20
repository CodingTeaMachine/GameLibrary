<script setup lang="ts">

import type { GameListResult } from "~/lib/domain/game/types/GameListResult";
import GameCard from "~/components/pages/library/GameCard.vue";

type Props = {
	gameList: GameListResult[]
}

const props = defineProps<Props>();

const GAME_CARD_WIDTH = 238;
const GAME_CARD_HEIGHT = 317;
const GAME_CARD_GAP = 16;

const containerRef = ref<HTMLDivElement | null>(null);
const { width } = useElementSize(containerRef);

const columns = computed<number>(() => {
	if (!width.value) return 1;
	const cols = Math.floor((width.value + GAME_CARD_GAP) / (GAME_CARD_WIDTH + GAME_CARD_GAP));
	return Math.max(1, cols);
});

// only rebuild rows when columns actually changes, not on every width tick
const rows = computed<GameListResult[][]>(() => {
	const cols = columns.value;
	const result: GameListResult[][] = [];
	for (let i = 0; i < props.gameList.length; i += cols) {
		result.push(props.gameList.slice(i, i + cols));
	}
	return result;
});

const { list, containerProps, wrapperProps } = useVirtualList(rows, {
	itemHeight: GAME_CARD_HEIGHT + GAME_CARD_GAP, // card height + row gap, adjust to your GameCard,
	overscan: 3
});

</script>

<template>
	<div ref="containerRef" class="justify-center">
		<div v-bind="containerProps" style="height: 800px">
			<div v-bind="wrapperProps">
				<div v-for="row in list" :key="row.index" class="grid gap-4 justify-center mb-4"
				     :style="{gridTemplateColumns: `repeat(auto-fill, ${GAME_CARD_WIDTH}px)`}">
					<GameCard v-for="game in row.data" :key="game.Id" :game="game" :imageHeight="GAME_CARD_HEIGHT"
					          :imageWidth="GAME_CARD_WIDTH"/>
				</div>
			</div>
		</div>
	</div>
</template>