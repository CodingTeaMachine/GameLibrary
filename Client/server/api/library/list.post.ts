import { type AxiosError } from "axios";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { readValidatedBody } from "#imports";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { createHttp } from "~/server/utils/http";
import { ListGamesSchema } from "~/server/utils/schemas/game/ListSchemas";


export default defineEventHandler(async (event): Promise<ListGameResponse | void> => {

	const requestParams = await readValidatedBody(event, ListGamesSchema.safeParse);

	if (requestParams.success === false) {
		return sendError(event, useGenericErrorHandler({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: requestParams.error.issues.map(issue => issue.message).join(", "), // TODO: i18n
		}));
	}

	try {
		const http = createHttp(event);
		const { data } = await http.post<ListGameResponse>("/api/games/list", {
			StorefrontId:
			requestParams.data.StorefrontId,
			Filters: requestParams.data.filterAndSort.filters.map(filter => ({
				Name: filter.name,
				Value: filter.value,
			})),
			Sort: {
				Field: requestParams.data.filterAndSort.sort.field,
				Direction: requestParams.data.filterAndSort.sort.direction
			},
		});
		return data;
	} catch (error) {
		const axiosError = error as AxiosError<ApiError>;
		return sendError(event, useGenericErrorHandler(axiosError));
	}
});
