import { type AxiosError } from "axios";

import { Storefront } from "~/lib/constants/Storefront";
import { sendRedirect } from "#imports";
import { Routes } from "~/lib/Routes";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event): Promise<void> => {

	const epicGamesCode = getQuery(event).code ?? null;

	if (epicGamesCode == null) {
		throw createError({
			statusCode: 400,
			statusMessage: "An error occured during login.", // TODO: i18n
		});
	}

	try {
		const http = createHttp(event);
		await http.post<void>(`api/storefront/epicgames/login`, {
			StorefrontId: Storefront.EpicGamesStore,
			Token: epicGamesCode,
		});

		sendRedirect(event, Routes.Library);
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
});