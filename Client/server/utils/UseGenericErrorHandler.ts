import { isAxiosError, type AxiosError } from "axios";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";

export const useGenericErrorHandler = (error: unknown) => {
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
};