import { isAxiosError, type AxiosError } from "axios";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import type { ListGameResponse } from "~/lib/domain/game/types/ListGameResponse";

export default defineEventHandler(async (event): Promise<ListGameResponse> => {
	
	try {
		const http = createHttp(event);
		const {data} = await http.post<ListGameResponse>("/api/library-provider/steam/list", {});
		return data;
	} catch (error) {
		if (isAxiosError(error)) {
			const axiosError = error as AxiosError<ApiError>;
			throw createError({
				statusCode: axiosError.status,
				statusMessage: axiosError.response?.data.message
			});
		}

		throw createError({
			statusCode: HTTPStatusCode.INTERNAL_SERVER_ERROR,
			statusMessage: t.value("errors.unknown_error"),
		});
	}
});
