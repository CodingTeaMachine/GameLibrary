import { parseCookies, setCookie } from 'h3';

import { CookieNames } from "~/lib/constants/CookieNames";
import { createHttp } from "~/server/utils/http";
import type { TokenResponse } from "~/lib/domain/user/types/Login";

export default defineNuxtPlugin(async (nuxtApp) => {
	const event = nuxtApp.ssrContext?.event;
	if (event === undefined) return;

	
	const userStore = useUserStore();
	const cookies = parseCookies(event);
	
	const refreshToken = cookies[CookieNames.RefreshToken];
	if (!refreshToken) return;

	const accessToken = cookies[CookieNames.AccessToken];
	if (!accessToken) {
		try {
			const http = createHttp(event);
			const { data } = await http.post<TokenResponse>("refresh", { refreshToken });

			setCookie(event, CookieNames.AccessToken, data.AccessToken, {
				httpOnly: true,
				sameSite: 'strict',
				path: '/',
				expires: new Date(Date.now() + data.ExpiresIn * 1000)
			});


			setCookie(event, CookieNames.RefreshToken, data.RefreshToken, {
				httpOnly: true,
				sameSite: 'strict',
				path: '/'
			});


			event.node.req.headers.cookie += `; ${CookieNames.AccessToken}=${data.AccessToken}`;
			event.node.req.headers.cookie += `; ${CookieNames.RefreshToken}=${data.RefreshToken}`;
		} catch {return;}
	}

	if (!userStore.isUserDataFetched) {
		try {
			const http = createHttp(event);
			const user = await http.get('/api/session/user');
			userStore.setUser(user.data);
		} catch {}
	}
});