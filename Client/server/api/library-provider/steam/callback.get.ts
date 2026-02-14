import { LibraryProvider } from "~/lib/constants/LibraryProvider";

import { sendRedirect } from "#imports";
import { Routes } from "~/lib/Routes";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event): Promise<void> => {
	const steamId = getQuery(event).steamId ?? null;
	
	if(steamId == null) {
		throw createError({
			statusCode: 400,
			statusMessage: "An error occured during login.",
		})
	}
	
	try {
		const http = createHttp(event);
		await http.post<void>(`api/library-provider-connections/connect`, {
			LibraryProviderId: LibraryProvider.Steam,
			Token: steamId,
		});

		sendRedirect(event, Routes.LibraryAll);
	} catch (error) {
		useGenericErrorHandler(error);
	}

});