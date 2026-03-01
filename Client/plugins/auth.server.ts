import { parseCookies, setCookie } from 'h3';

import { CookieNames } from "~/lib/constants/CookieNames";
import { createHttp } from "~/server/utils/http";

export default defineNuxtPlugin(async (nuxtApp) => {
	const event = nuxtApp.ssrContext?.event;
	if (event === undefined) return;
	
	const http = createHttp(event);
	const userStore = useUserStore();
	const cookies = parseCookies(event);
	
	const refreshToken = cookies[CookieNames.RefreshToken];
	if (!refreshToken) return;

	const accessToken = cookies[CookieNames.AccessToken];
	if (!accessToken) {
		try {
			const response = await $fetch<{ accessToken: string, refreshToken: string }>(
				"/api/auth/refresh",
				{
					method: 'POST',
					headers: {
						Cookie: `${CookieNames.RefreshToken}=${refreshToken}`
					}
				}
			);

			console.log({response});

			setCookie(event, CookieNames.AccessToken, response.accessToken, { httpOnly: true, secure: true, sameSite: 'strict' });
			setCookie(event, CookieNames.RefreshToken, response.refreshToken, { httpOnly: true, secure: true, sameSite: 'strict' });
		} catch {return;}
	}

	if (!userStore.isUserDataFetched) {
		try {
			const user = await http.get('/api/session/user');
			userStore.setUser(user.data);
		} catch (error) {
			console.log("session error", {error});
		}
	}
});