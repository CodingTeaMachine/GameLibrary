import { type AxiosError } from "axios";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { getValidatedRouterParams } from "#imports";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { StorefrontParamSchema } from "~/server/utils/schemas/storefront/storefrontParam";
import { createHttp } from "~/server/utils/http";


export default defineEventHandler(async (event): Promise<ListGameResponse | void> => {
	
	const requestParams = await getValidatedRouterParams(event, StorefrontParamSchema.safeParse);
	
	if(requestParams.success === false) {
		return sendError(event, useGenericErrorHandler({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Unsupported storefront: " + (requestParams.error.issues[0].input as string ?? "unknown"), // TODO: i18n
		}));
	}
	
	try {
		const http = createHttp(event);
		const {data} = await http.post<ListGameResponse>(`/api/games/${requestParams.data.storefront}/list`, {});
		return data;
	} catch (error) {
		const axiosError = error as AxiosError<ApiError>;
		console.log({error: axiosError.config.headers});
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
});
