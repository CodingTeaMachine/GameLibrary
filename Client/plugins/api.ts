import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import { CookieNames } from "~/lib/constants/CookieNames";
import { useUserStore } from "~/stores/UserStore";

export default defineNuxtPlugin((nuxtApp) => {
	const api = $fetch.create({
		onRequest({ options }) {
			const accessToken = useCookie(CookieNames.AccessToken);
			if (accessToken.value) {
				options.headers.set('Authorization', `Bearer ${accessToken.value}`);
			}

			options.credentials = 'include';
		},

		async onResponseError({ request, response }) {
			const url = typeof request === 'string' ? request : request.url;
			if (response.status === HTTPStatusCode.UNAUTHORIZED && !url.includes('/api/auth')) {
				await useUserStore().refresh();
			}
		},
	})

	return { 
		provide: {
			api
		}
	};
});