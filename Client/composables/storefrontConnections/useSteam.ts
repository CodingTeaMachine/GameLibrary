import type { SteamLoginResponse } from "~/lib/domain/storefront/steam/types/login";
import type { StorefrontIntegration } from "~/lib/types/StorefrontIntegration";

export const useSteam = (): StorefrontIntegration => {
	
	const {$api} = useNuxtApp();

	const login = async () => {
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
		login,
	}
	
}

