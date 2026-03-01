import { isAxiosError, type AxiosError } from "axios";

import { createHttp } from "~/server/utils/http";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";

import { type UserSession } from "~/lib/domain/user/types/UserSession";

export default defineEventHandler(async (event): Promise<UserSession> => {
	const refreshToken = getCookie(event, "refreshToken");

	if(refreshToken === undefined) {
		throw createError({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			statusMessage: "Refresh token not set on request", // TODO: i18n
		});
	}

	try {
		const http = createHttp(event);
		const response = await http.get<UserSession>("api/session/user");
		return response.data;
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