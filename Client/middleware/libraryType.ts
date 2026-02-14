import { Routes } from "~/lib/Routes";

export default defineNuxtRouteMiddleware((to) => {
	
	const provider = to.params.provider as string | undefined;
	
	if(provider === undefined) {
		return navigateTo(Routes.LibraryAll);
	}
	
	if(provider === "all") {
		return;
	}
	
	const userStore = useUserStore();

	const connectedLibraryProviderNames = userStore
		.userSession
		?.ConnectedLibraryProviders
		.map(connectedLibraryProvider => connectedLibraryProvider.Name.toLowerCase()) ?? [];
	
	if(!connectedLibraryProviderNames.includes(provider.toLowerCase())) {
		return navigateTo(Routes.LibraryAll);
	}


})