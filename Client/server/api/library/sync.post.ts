import type { AxiosError } from "axios";

import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { StorefrontParamSchema } from "~/server/utils/schemas/storefront/storefrontParam";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import { readValidatedBody } from "#imports";

export default defineEventHandler(async (event) => {
	const requestParams = await readValidatedBody(event, StorefrontParamSchema.safeParse);

	if(requestParams.success === false) {
		return sendError(event, useGenericErrorHandler({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Unsupported storefront: " + (requestParams.error.issues[0].input as string ?? "unknown"), // TODO: i18n
		}));
	}

	try {
		const http = createHttp(event);
		const response = await http.post<string>(`/api/storefront/sync`, { StorefrontId: requestParams.data.StorefrontId });

		return { jobId: response.data };
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
})