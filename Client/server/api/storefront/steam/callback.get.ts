import { type AxiosError } from "axios";

import { Storefront } from "~/lib/constants/Storefront";

import { sendRedirect } from "#imports";
import { Routes } from "~/lib/Routes";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event): Promise<void> => {
	const steamId = getQuery(event).steamId ?? null;
	
	if(steamId == null) {
		throw createError({
			statusCode: 400,
			statusMessage: "An error occured during login.", // TODO: i18n
		})
	}
	
	try {
		const http = createHttp(event);
		await http.post<void>(`api/storefront/connections/connect`, {
			StorefrontId: Storefront.Steam,
			Token: steamId,
		});

		sendRedirect(event, Routes.LibraryAll);
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}

});