import type { StorefrontIntegration } from "~/lib/types/StorefrontIntegration";
import { EpicGamesLoginEventBus, EventType } from "~/lib/events/EpicGamesLoginEventBus";

const clientId = "34a02cf8f4414e29b15921876da36f9a";
const redirectUri = encodeURIComponent(`https://www.epicgames.com/id/api/redirect?clientId=${ clientId }&responseType=code`);

const epicGamesLoginUrl = `https://www.epicgames.com/id/login?redirectUrl=${ redirectUri }`;
export const useEpicGames = (): StorefrontIntegration => {

	const login = async () => {
		EpicGamesLoginEventBus.publish(EventType.OPEN_LOGIN_CODE_DIALOG);
		console.log(epicGamesLoginUrl);
		window.open(epicGamesLoginUrl, "_blank")?.focus();
	};

	return {
		login
	};
};