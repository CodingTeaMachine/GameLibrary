import { type AxiosError } from "axios";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { readValidatedBody } from "#imports";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { StorefrontParamSchema } from "~/server/utils/schemas/storefront/storefrontParam";
import { createHttp } from "~/server/utils/http";


export default defineEventHandler(async (event): Promise<ListGameResponse | void> => {
	
	const requestParams = await readValidatedBody(event, StorefrontParamSchema.safeParse);
	
	if(requestParams.success === false) {
		return sendError(event, useGenericErrorHandler({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Unsupported storefront: " + (requestParams.error.issues[0].input as string ?? "unknown"), // TODO: i18n
		}));
	}
	
	try {
		const http = createHttp(event);
		const {data} = await http.post<ListGameResponse>("/api/games/list", {StorefrontId: requestParams.data.StorefrontId});
		return data;
	} catch (error) {
		const axiosError = error as AxiosError<ApiError>;
		return sendError(event, useGenericErrorHandler(axiosError));
	}
});
