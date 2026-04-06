import { z } from "zod";
import { StorefrontParamSchema } from "~/server/utils/schemas/storefront/storefrontParam";
import { sortDirection } from "~/lib/domain/game/types/FilterAndSortInput";

export const FilterSchema = z.object({
	field: z.string(),
	value: z.any(),
});

export const SortSchema = z.object({
	field: z.string(),
	direction: z.nativeEnum(sortDirection)
});

export const FilterAndSortSchema = z.object({
	filters: z.array(FilterSchema),
	sort: SortSchema
});

export const ListGamesSchema = StorefrontParamSchema.extend({
	filterAndSort: FilterAndSortSchema
});