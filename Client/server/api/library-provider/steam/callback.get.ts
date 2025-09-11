import { LibraryProvider } from "~/lib/constants/LibraryProvider";

import { sendRedirect } from "#imports";
import { Routes } from "~/lib/Routes";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event): Promise<void> => {
	console.log("was here boss");
	const steamId = getQuery(event).steamId ?? null;
	
	if(steamId == null) {
		throw createError({
			statusCode: 400,
			statusMessage: "An error accured during login.",
		})
	}
	
	try {
		const http = createHttp(event);
		await http.post<void>(`api/LibraryProviderLogin/SetLogin`, {
			LibraryProviderId: LibraryProvider.Steam,
			Token: steamId,
		});

		sendRedirect(event, Routes.LibraryAll);
	} catch (error) {
		useGenericErrorHandler(error);
	}

});