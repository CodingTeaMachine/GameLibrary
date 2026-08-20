import { type AxiosError } from "axios";

import { readValidatedBody, sendRedirect } from "#imports";
import { Routes } from "~/lib/Routes";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";
import { StorefrontConnectSchema } from "~/server/utils/schemas/storefront/connect";

export default defineEventHandler(async (event): Promise<void> => {

	const requestParams = await readValidatedBody(event, StorefrontConnectSchema.safeParse);

	if (!requestParams.success) {
		throw createError({
			statusCode: 400,
			statusMessage: "Invalid input schema", // TODO: i18n
		});
	}

	try {
		const http = createHttp(event);
		await http.post<void>(`api/storefront/epic-games/login`, {
			Code: requestParams.data.code,
		});

		sendRedirect(event, Routes.Library);
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
});