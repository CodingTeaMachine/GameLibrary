import { CookieNames } from "~/lib/constants/CookieNames";

export default defineNuxtPlugin(async () => {
	const userStore = useUserStore();
	const accessToken = useCookie(CookieNames.AccessToken);

	if (accessToken.value === undefined) {
		try {
			await userStore.refresh();
		} catch (e) {}
	}

	if (accessToken.value !== undefined && userStore.isUserDataFetched === false) {
		try {
			await userStore.fetchUser();
		} catch (e) {}
	}
});
