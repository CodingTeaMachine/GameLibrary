import { type SteamLoginResponse } from "~/lib/domain/libraryProvider/steam/types/login";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event): Promise<SteamLoginResponse | undefined> => {

	const returnUrl = getQuery(event).returnUrl ?? "/";

	try {
		const http = createHttp(event);
		const { data } = await http.get<SteamLoginResponse>("api/library-provider/steam/login", { params: { returnUrl } });
		return data;
	} catch (error) {
		useGenericErrorHandler(error);
	}
});