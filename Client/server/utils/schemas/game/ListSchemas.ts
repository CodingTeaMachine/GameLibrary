import { z } from "zod";
import { StorefrontParamSchema } from "~/server/utils/schemas/storefront/storefrontParam";
import { sortDirection } from "~/lib/domain/game/types/FilterAndSortInput";
import { FilterOperator } from "~/lib/helpers/FilterOperator";

export const FilterSchema = z.object({
	Field: z.string(),
	Value: z.any(),
	Operator: z.enum(FilterOperator).optional(),
});

export const SortSchema = z.object({
	Field: z.string(),
	Direction: z.nativeEnum(sortDirection)
});

export const FilterAndSortSchema = z.object({
	Filters: z.array(FilterSchema),
	Sort: SortSchema
});

export const ListGamesSchema = StorefrontParamSchema.extend({
	FilterAndSort: FilterAndSortSchema
});