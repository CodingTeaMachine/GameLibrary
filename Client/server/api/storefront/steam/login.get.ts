import {type AxiosError} from 'axios'

import { type SteamLoginResponse } from "~/lib/domain/storefront/steam/types/login";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event): Promise<SteamLoginResponse | undefined | void> => {

	const returnUrl = getQuery(event).returnUrl ?? "/";

	try {
		const http = createHttp(event);
		const { data } = await http.get<SteamLoginResponse>("api/storefront/steam/login", { params: { returnUrl } });
		return data;
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
});