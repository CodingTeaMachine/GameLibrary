import { isAxiosError, type AxiosError } from "axios";

import { createHttp } from "~/server/utils/http";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { TokenResponse } from "~/lib/types/auth/Login";
import { CookieNames } from "~/lib/constants/CookieNames";

export default defineEventHandler(async (event): Promise<void> => {

	const refreshToken = getCookie(event, "refreshToken");

	if(refreshToken === undefined) {
		throw createError({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Refresh token not set on request",
		});
	}

	try {
		const http = createHttp(event);
		const { data } = await http.post<TokenResponse>("refresh", { refreshToken });

		setCookie(event, CookieNames.AccessToken, data.accessToken, { expires: new Date(Date.now() + data.expiresIn) });
		setCookie(event, CookieNames.RefreshToken, data.refreshToken, { httpOnly: true, });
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