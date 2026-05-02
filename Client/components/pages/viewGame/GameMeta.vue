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
				<div> {{ game.ReleaseDate ? formatDateTimeToDate(game.ReleaseDate) : "" }}</div>
			</div>
			<div>
				<div class="font-bold">Publisher(s)</div>
				<div>
					<template v-for="(publisher, index) in game.Publishers" :key="publisher.Id">
						<span>
							{{ publisher.Name }}
						</span>
						<span v-if="index < game.Publishers.length - 1"> | </span>
					</template>
				</div>
			</div>
			<div>
				<div class="font-bold">Developer(s)</div>
				<div>
					<template v-for="(developer, index) in game.Developers" :key="developer.Id">
						<span>
							{{ developer.Name }}
						</span>
						<span v-if="index < game.Developers.length - 1"> | </span>
					</template>
				</div>
			</div>
		</div>
		<div class="grid grid-rows-3 gap-2">
			<div>
				<div class="font-bold">Franchise(s)</div>
				<div> TODO</div>
			</div>
			<div>
				<div class="font-bold">Genres</div>
				<div>
					<template v-for="(genre, index) in game.Genres" :key="genre.Id">
						<span>
							{{ genre.Name }}
						</span>
						<span v-if="index < game.Genres.length - 1"> | </span>
					</template>
				</div>
			</div>
			<div>
				<div class="font-bold">Themes</div>
				<div> TODO</div>
			</div>
		</div>
		<div class="grid grid-rows-3 gap-2">
			<div>
				<div class="font-bold">Age ratings</div>
				<div> TODO</div>
			</div>
			<div>
				<div class="font-bold">Localizations</div>
				<div> TODO</div>
			</div>
			<div>
				<div class="font-bold">Associated websites</div>
				<div> TODO</div>
			</div>
		</div>
	</div>

</template>

<style scoped>

</style>