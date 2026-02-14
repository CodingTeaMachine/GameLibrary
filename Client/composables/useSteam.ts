import { api } from "~/lib/Api";
import type { SteamLoginResponse } from "~/lib/domain/libraryProvider/steam/types/login";

export const useSteam = () => {
	const linkSteamAccount = async () => {
		try {
			const response = await api<SteamLoginResponse>(
				"/api/library-provider/steam/login", 
				{
					method: "GET", 
					query: {
						returnUrl: window.location.origin + "/api/library-provider/steam/callback",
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

