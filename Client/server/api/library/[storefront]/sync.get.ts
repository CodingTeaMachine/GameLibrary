import type {AxiosError} from 'axios'

import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { StorefrontParamSchema } from "~/server/utils/schemas/storefront/storefrontParam";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";

export default defineEventHandler(async (event) => {
	const requestParams = await getValidatedRouterParams(event, StorefrontParamSchema.safeParse);

	if(requestParams.success === false) {
		return sendError(event, useGenericErrorHandler({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Unsupported storefront: " + (requestParams.error.issues[0].input as string ?? "unknown"), // TODO: i18n support
		}));
	}

	try {
		const http = createHttp(event);
		await http.get(`/api/storefront/${requestParams.data.storefront}/sync`);
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
})