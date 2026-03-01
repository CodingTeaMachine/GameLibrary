import { isAxiosError, type AxiosError } from "axios";

import { createHttp } from "~/server/utils/http";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { TokenResponse } from "~/lib/domain/user/types/Login";
import { CookieNames } from "~/lib/constants/CookieNames";


export default defineEventHandler(async (event) => {
	const refreshToken = getCookie(event, CookieNames.RefreshToken);

	if (!refreshToken) {
		throw createError({ statusCode: 401, message: 'No refresh token' });
	}

	const http = createHttp(event);
	const { data } = await http.post<TokenResponse>("refresh", { refreshToken });

	// Set new tokens as HttpOnly cookies on the da
	setCookie(event, CookieNames.AccessToken, data.AccessToken, {
		httpOnly: true,
		secure: true,
		sameSite: 'strict',
		path: '/',
		expires: new Date(Date.now() + data.ExpiresIn)
	});

	setCookie(event, CookieNames.RefreshToken, data.RefreshToken, {
		httpOnly: true,
		secure: true,
		sameSite: 'strict',
		path: '/'
	});

	return { success: true };
});