import { LibraryProvider } from "~/lib/constants/LibraryProvider";
import { Routes } from "~/lib/Routes";

export default defineNuxtRouteMiddleware((to) => {
	
	if(to.params.provider === undefined) {
		return navigateTo(Routes.LibraryAll);
	}
	
	if(to.params.provider === "all") {
		return;
	}
	
	if(!Object.values(LibraryProvider).includes(to.params.provider)) {
		return navigateTo(Routes.LibraryAll);
	}

	const userStore = useUserStore();

	const connectedLibraryProviderNames = userStore.userSession?.ConnectedLibraryProviders.map(connectedLibraryProvider => connectedLibraryProvider.name) ?? [];

	if(!connectedLibraryProviderNames.includes(to.params.provider)) {
		return navigateTo(Routes.LibraryAll);
	}


})