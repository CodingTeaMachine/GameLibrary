import type { StorefrontIntegration } from "~/lib/types/StorefrontIntegration";

const clientId = "34a02cf8f4414e29b15921876da36f9a";


const epicGamesLoginUrl = `https://www.epicgames.com/id/authorize?clientId=${ clientId }&response_type=code&redirectUri=${ window.location.origin }/api/storefront/epic-games/callback`;

export const useEpicGames = (): StorefrontIntegration => {

	const login = async () => {
		window.open(epicGamesLoginUrl, "_blank")?.focus();
	};

	return {
		login
	};
};