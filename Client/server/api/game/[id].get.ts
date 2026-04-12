import { type AxiosError } from "axios";

import { getValidatedRouterParams } from "#imports";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import { createHttp } from "~/server/utils/http";
import { IdSchema } from "~/server/utils/schemas/IdSchema";
import type { GetGameResponse } from "~/lib/domain/game/types/GetGameResponse";

export default defineEventHandler(async (event): Promise<GetGameResponse | void> => {

	const requestParams = await getValidatedRouterParams(event, IdSchema.safeParse);

	if (requestParams.success === false) {
		return sendError(event, useGenericErrorHandler({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: requestParams.error.issues.map(issue => issue.message).join(", "), // TODO: i18n
		}));
	}

	try {
		const http = createHttp(event);
		const { data } = await http.get<GetGameResponse>(`/api/game/${ requestParams.data.id }`);
		return data;
	} catch (error) {
		const axiosError = error as AxiosError<ApiError>;
		return sendError(event, useGenericErrorHandler(axiosError));
	}
});
