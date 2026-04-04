export type FilterAndSortInput = {
	sort: SortOptions,
	filters: FilterOptions[],
};

export enum sortDirection {
	Ascending = 0,
	Descending = 1,
}

export type SortOptions = {
	field: string,
	direction: sortDirection,
}

export type SortOptionsListItem = {
	icon: string;
	title: string;
} & SortOptions;

export type FilterOptions = {
	field: string,
	value: string | number | boolean | string[] | number[] | boolean[],
};
