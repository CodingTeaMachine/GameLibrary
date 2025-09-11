import { type SteamLoginResponse } from "~/lib/types/loginProviders/steam";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event): Promise<SteamLoginResponse | undefined> => {

	const returnUrl = getQuery(event).returnUrl ?? "/";

	try {
		const http = createHttp(event);
		const { data } = await http.get<SteamLoginResponse>("api/LibraryProvider/Steam/Login", { params: { returnUrl } });
		return data;
	} catch (error) {
		useGenericErrorHandler(error);
	}
});