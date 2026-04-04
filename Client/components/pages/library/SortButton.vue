<script setup lang="ts">
import { sortDirection, type SortOptions, type SortOptionsListItem } from "~/lib/domain/game/types/FilterAndSortInput";
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuTrigger
} from "~/components/shadcn/ui/dropdown-menu";
import { Button } from "~/components/shadcn/ui/button";

const model = defineModel<SortOptions>();

const { $i18n } = useNuxtApp();

const sortOptionsList: SortOptionsListItem[] = [
	{
		icon: "lucide-arrow-down-a-z",
		field: "Game.Name",
		title: $i18n.t('pages.library.sort_fields.name'),
		direction: sortDirection.Ascending,
	},
	{
		icon: "lucide-arrow-down-z-a",
		field: "Game.Name",
		title: $i18n.t('pages.library.sort_fields.name'),
		direction: sortDirection.Descending,
	},
];

function setSelectedSortOption(sortOption: SortOptionsListItem) {
	model.value = {
		field: sortOption.field,
		direction: sortOption.direction
	}
}

const selectedSortOptionListItem = computed<SortOptionsListItem>(() => sortOptionsList.find(sortOption => sortOption.field === model.value?.field && sortOption.direction === model.value?.direction) ?? sortOptionsList[0]!);

onMounted(() => {
	setSelectedSortOption(sortOptionsList[0]!)
})

</script>

<template>
	<DropdownMenu>
		<DropdownMenuTrigger as-child>
			<Button size="icon" aria-label="Sort" variant="outline">
				<Icon :name="selectedSortOptionListItem.icon" :size="18"/>
			</Button>
		</DropdownMenuTrigger>
		<DropdownMenuContent>
			<DropdownMenuItem v-for="sortOption in sortOptionsList" @click="() => setSelectedSortOption(sortOption)">
				<Icon :name="sortOption.icon" :size="18"/>
				{{ sortOption.title }}
			</DropdownMenuItem>
		</DropdownMenuContent>
	</DropdownMenu>
</template>

<style scoped>

</style>