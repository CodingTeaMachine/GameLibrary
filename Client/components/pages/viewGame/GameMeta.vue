<script setup lang="ts">
import type { GameViewDto } from "~/lib/domain/game/types/GetGameResponse";
import { formatDateTimeToDate } from "~/lib/formatters";

type Props = {
	game: GameViewDto
}

const props = defineProps<Props>();

/**
 * TODO:
 *  -   age_ratings
 *  -   franchise
 *  - game_localizations
 *  -   themes
 *  - websites
 */

</script>

<template>

	<div class="grid grid-cols-3 gap-2 w-full h-48">
		<div class="grid grid-rows-3 gap-2">
			<div>
				<div class="font-bold">Release date</div>
				<div> {{ game.ReleaseDate ? formatDateTimeToDate(game.ReleaseDate) : "Unknown" }}</div>
			</div>
			<div>
				<div class="font-bold">Publisher(s)</div>
				<div v-if="game.Publishers !== undefined &&  game.Publishers.length > 0">
					<template v-for="(publisher, index) in game.Publishers" :key="publisher.Id">
						<span>{{ publisher.Name }}</span>
						<span v-if="index < game.Publishers.length - 1"> | </span>
					</template>
				</div>
				<div v-else>Unknown</div>
			</div>
			<div>
				<div class="font-bold">Developer(s)</div>
				<div v-if="game.Developers !== undefined && game.Developers.length > 0">
					<template v-for="(developer, index) in game.Developers" :key="developer.Id">
						<span>
							{{ developer.Name }}
						</span>
						<span v-if="index < game.Developers.length - 1"> | </span>
					</template>
				</div>
				<div v-else>Unknown</div>
			</div>
		</div>
		<div class="grid grid-rows-3 gap-2">
			<div>
				<div class="font-bold">Franchise</div>
				<div> {{ game.Franchise ? game.Franchise?.Name : "Unknown" }}</div>
			</div>
			<div>
				<div class="font-bold">Genres</div>
				<div v-if="game.Genres !== undefined && game.Genres.length > 0">
					<template v-for="(genre, index) in game.Genres" :key="genre.Id">
						<span>
							{{ genre.Name }}
						</span>
						<span v-if="index < game.Genres.length - 1"> | </span>
					</template>
				</div>
				<div v-else>Unknown</div>
			</div>
			<div>
				<div class="font-bold">Theme(s)</div>
				<div v-if="game.Themes !== undefined && game.Themes.length > 0">
					<template v-for="(theme, index) in game.Themes" :key="theme.Id">
						<span>
							{{ theme.Name }}
						</span>
						<span v-if="index < game.Themes.length - 1"> | </span>
					</template>
				</div>
				<div v-else>Unknown</div>
			</div>
		</div>
		<div class="grid grid-rows-3 gap-2">
			<div>
				<div class="font-bold">Age ratings</div>
				<div>TODO</div>
			</div>
			<div>
				<div class="font-bold">Localizations</div>
				<div>TODO</div>
			</div>
			<div>
				<div class="font-bold">Associated websites</div>
				<div>TODO</div>
			</div>
		</div>
	</div>

</template>

<style scoped>

</style>