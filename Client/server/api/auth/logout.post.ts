import { isAxiosError, type AxiosError } from "axios";

import { createHttp } from "~/server/utils/http";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import { CookieNames } from "~/lib/constants/CookieNames";

export default defineEventHandler(async (event): Promise<void> => {

	const refreshToken = getCookie(event, "refreshToken");

	if(refreshToken === undefined) {
		throw createError({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Refresh token not set on request", //TODO: i18n
		});
	}
	
	try {
		const http = createHttp(event);
		await http.post("/api/session/logout", { refreshToken });
		
		deleteCookie(event, CookieNames.AccessToken);
		deleteCookie(event, CookieNames.RefreshToken);
	} catch (error) {
		if (isAxiosError(error)) {
			const axiosError = error as AxiosError<ApiError>;
			throw createError({
				statusCode: axiosError.status,
				statusMessage: axiosError.response?.data.message
			});
		}

		throw createError({
			statusCode: HTTPStatusCode.INTERNAL_SERVER_ERROR,
			statusMessage: t.value("errors.unknown_error"),
		});
	}

});