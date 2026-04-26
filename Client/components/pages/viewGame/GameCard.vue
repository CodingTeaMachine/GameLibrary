<script setup lang="ts">
import { CircleQuestionMark } from "lucide-vue-next";

import { Card, CardContent } from "~/components/shadcn/ui/card";
import type { GetGameResponseGame } from "~/lib/domain/game/types/GetGameResponse";

type Props = {
	game: GetGameResponseGame
}

const props = defineProps<Props>();
</script>

<template>
	<Card class="w-fit h-fit bg-secondary py-2">
		<CardContent class="px-2">
			<div class="w-[238px] h-[317px]">
				<img
					v-if="game.CoverUrl"
					:src="game.CoverUrl"
					:alt="game.Name"
					class="w-full h-full object-contain  rounded"
				/>

				<div
					v-else
					class="w-full h-full bg-stone-800 rounded border-dashed border-2 border-stone-600"
				>
					<div class="flex flex-col items-center justify-center h-full">
						<CircleQuestionMark/>
					</div>
				</div>
			</div>
		</CardContent>
	</Card>
</template>

<style scoped>

</style>