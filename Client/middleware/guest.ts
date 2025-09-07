import { Routes } from "~/lib/Routes";

export default defineNuxtRouteMiddleware(async () => {

	if (import.meta.server) return
	
	const userStore = useUserStore();
	
	if(userStore.isUserDataFetched === true) {
		return navigateTo(Routes.Home);
	}


})