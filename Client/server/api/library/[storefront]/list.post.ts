import { type AxiosError } from "axios";
import { z } from "zod";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";
import { getValidatedRouterParams } from "#imports";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { storefrontNameSchema } from "~/lib/constants/Storefront";


const StorefrontParamsSchema = z.object({
	storefront: storefrontNameSchema,
})

export default defineEventHandler(async (event): Promise<ListGameResponse | void> => {
	
	const requestParams = await getValidatedRouterParams(event, StorefrontParamsSchema.safeParse);
	
	if(requestParams.success === false) {
		return sendError(event, useGenericErrorHandler({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Unsupported storefront: " + (requestParams.error.issues[0].input as string ?? "unknown"), // TODO: i18n support
		}));
	}
	
	try {
		const http = createHttp(event);
		const {data} = await http.post<ListGameResponse>(`/api/games/${requestParams.data.storefront}/list`, {});
		return data;
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
});
