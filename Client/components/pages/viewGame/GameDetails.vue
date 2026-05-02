<script setup lang="ts">

import type { GameViewDto } from "~/lib/domain/game/types/GetGameResponse";
import { Card, CardContent, CardHeader, CardTitle } from "~/components/shadcn/ui/card";
import CollapsibleDescription from "~/components/pages/viewGame/CollapsibleDescription.vue";
import StorefrontBadges from "~/components/pages/viewGame/StorefrontBadges.vue";
import GameMeta from "~/components/pages/viewGame/GameMeta.vue";


const { $i18n } = useNuxtApp();

type Props = {
	game: GameViewDto,
	ownedOnStorefrontIds: number[]
}

const props = defineProps<Props>();

const gameSummary = computed(() => props.game.Summary ?? $i18n.t("pages.view_game.no_summary"));


</script>

<template>
	<Card class="w-full h-fit bg-secondary/70">
		<CardHeader>
			<CardTitle class="font-bold text-xl">{{ game.Name }}</CardTitle>
		</CardHeader>
		<CardContent class="flex flex-col gap-2">

			<div class="font-bold">{{ $i18n.t("pages.view_game.details") }}</div>

			<GameMeta :game="game" class="px-4"/>

			<div class="font-bold">{{ $i18n.t("pages.view_game.summary") }}</div>
			<CollapsibleDescription :text="gameSummary" :max-lines="5" class="px-4"/>

			<div class="font-bold">{{ $i18n.t("pages.view_game.available_on") }}</div>
			<StorefrontBadges :availableOnStorefrontIds="game.AvailableStorefrontIds"
			                  :ownedOnStorefrontIds="ownedOnStorefrontIds" class="px-4"/>
		</CardContent>
	</Card>
</template>

<style scoped>

</style>