import type { FilterOperator } from "~/lib/helpers/FilterOperator";

export type FilterAndSortInput = {
	Sort: SortOptions,
	Filters: FilterOptions[],
};

export enum sortDirection {
	Ascending = 0,
	Descending = 1,
}

export type SortOptions = {
	Field: string,
	Direction: sortDirection,
}

export type SortOptionsListItem = {
	icon: string;
	title: string;
} & SortOptions;

export type FilterOptions = {
	Field: string,
	Value: string | number | boolean | string[] | number[] | boolean[],
	Operator?: FilterOperator
};
