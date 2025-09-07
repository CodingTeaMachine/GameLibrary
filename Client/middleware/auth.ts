import { Routes } from "~/lib/Routes";

export default defineNuxtRouteMiddleware((to) => {

	if (import.meta.server) return
	
	const user = useUserStore();

	if(user.isUserDataFetched === false) {
		return navigateTo(Routes.Home);
	}
	
})