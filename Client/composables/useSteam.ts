import type { SteamLoginResponse } from "~/lib/domain/storefront/steam/types/login";

export const useSteam = () => {
	
	const {$api} = useNuxtApp();
	
	const linkSteamAccount = async () => {
		try {
			const response = await $api<SteamLoginResponse>(
				"/api/storefront/steam/login", 
				{
					method: "GET", 
					query: {
						returnUrl: window.location.origin + "/api/storefront/steam/callback",
					}
				});
			window.location.href = response.LoginUrl;
		} catch (error) {
			console.error('Failed to initiate Steam login:', error)
			throw error
		}
	}
	
	return {
		linkSteamAccount,
	}
	
}

