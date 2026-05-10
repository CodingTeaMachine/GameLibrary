<script setup lang="ts">
import type { GameViewDto } from "~/lib/domain/game/types/GetGameResponse";
import { formatDateTimeToDate } from "~/lib/formatters";
import { AllLanguages } from "~/lib/types/Igdb/ConstantTables/LanguageConst";
import type { Language } from "~/lib/types/Igdb/Models";
import { HoverCard, HoverCardContent, HoverCardTrigger } from "~/components/shadcn/ui/hover-card";
import { Button } from "~/components/shadcn/ui/button";

type Props = {
	game: GameViewDto
}

const props = defineProps<Props>();

/**
 * TODO:
 *  - age_ratings
 *  - websites
 */

const getLanguage = (languageId: number): Language => AllLanguages.find(l => l.id === languageId) as Language;

</script>

<template>

	<div class="grid grid-cols-3 gap-9 w-full h-fit">
		<!--row 1-->
		<div>
			<div class="font-bold">Release date</div>
			<div> {{ game.ReleaseDate ? formatDateTimeToDate(game.ReleaseDate) : "Unknown" }}</div>
		</div>

		<div>
			<div class="font-bold">Franchise</div>
			<div> {{ game.Franchise ? game.Franchise?.Name : "Unknown" }}</div>
		</div>

		<div>
			<div class="font-bold">Age ratings</div>
			<div v-if="game.AgeRatings !== undefined && game.AgeRatings.length > 0">
				<HoverCard v-for="ageRating in game.AgeRatings" :key="ageRating.Id">
					<HoverCardTrigger>
						<Button variant="link"> {{ ageRating.Organization?.name }}</Button>
					</HoverCardTrigger>
					<HoverCardContent>
						<div class="text-lg font-bold">{{ ageRating.Category?.rating }}</div>
						<ul class="pl-4">
							<li v-for="description in ageRating.Descriptions">{{ description.description }}</li>
						</ul>
					</HoverCardContent>
				</HoverCard>
			</div>
			<div v-else>Unknown</div>
		</div>

		<!--row 2-->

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
			<div class="font-bold">Associated websites</div>
			<div v-if="game.Websites !== undefined && game.Websites.length > 0">
				<template v-for="website in game.Websites" :key="website.Id">
					<a :href="website.Url" target="_blank">
						<Button variant="link">
							{{ website.Type.type }}
						</Button>
					</a>
				</template>
			</div>
			<div v-else>Unknown</div>
		</div>


		<!--row 3-->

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

		<div>
			<div class="font-bold">Supported languages</div>
			<div v-if="game.LanguageSupports !== undefined && Object.keys(game.LanguageSupports).length > 0">
				<HoverCard v-for="[languageId, languageSupportTypes] in Object.entries(game.LanguageSupports)"
				           :key="languageId">
					<HoverCardTrigger>
						<Button variant="link">{{ getLanguage(Number(languageId)).name }}</Button>
					</HoverCardTrigger>
					<HoverCardContent>
						<ul>
							<li v-for="languageSupportType in languageSupportTypes">{{ languageSupportType.Name }}</li>
						</ul>
					</HoverCardContent>
				</HoverCard>
			</div>
			<div v-else>Unknown</div>
		</div>
	</div>

</template>

<style scoped>

</style>