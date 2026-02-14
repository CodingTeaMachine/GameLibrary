import { isAxiosError, type AxiosError } from "axios";

import { createHttp } from "~/server/utils/http";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { TokenResponse } from "~/lib/domain/user/types/Login";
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

		setCookie(event, CookieNames.AccessToken, data.AccessToken, { expires: new Date(Date.now() + data.ExpiresIn) });
		setCookie(event, CookieNames.RefreshToken, data.RefreshToken, { httpOnly: true, });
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