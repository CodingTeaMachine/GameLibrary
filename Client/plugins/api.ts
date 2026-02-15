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

		async onResponseError({ response }) {
			if (response.status === HTTPStatusCode.UNAUTHORIZED) {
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