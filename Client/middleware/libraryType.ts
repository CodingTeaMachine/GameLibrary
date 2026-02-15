import { Routes } from "~/lib/Routes";

export default defineNuxtRouteMiddleware((to) => {
	
	const storefront = to.params.storefront as string | undefined;
	
	if(storefront === undefined) {
		return navigateTo(Routes.LibraryAll);
	}
	
	if(storefront === "all") {
		return;
	}
	
	const userStore = useUserStore();

	const connectedStorefrontNames = userStore
		.userSession
		?.ConnectedStorefronts
		.map(connectedStorefront => connectedStorefront.Name.toLowerCase()) ?? [];
	
	if(!connectedStorefrontNames.includes(storefront.toLowerCase())) {
		return navigateTo(Routes.LibraryAll);
	}


})