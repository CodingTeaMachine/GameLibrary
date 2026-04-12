import { type AxiosError, isAxiosError } from "axios";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";

export const useGenericErrorHandler = (error: AxiosError<ApiError> | {statusCode: HTTPStatusCode, statusMessage: string}) => {

	if (isAxiosError(error)) {
		return createError({
			statusCode: error.status,
			statusMessage: error.response?.data.message
		});
	}
	
	if(typeof error === 'object') {
		return createError({
			statusCode: error.statusCode ?? HTTPStatusCode.INTERNAL_SERVER_ERROR,
			statusMessage: error.statusMessage ?? t.value("errors.unknown_error"),
		});
	}

	return createError({
		statusCode: HTTPStatusCode.INTERNAL_SERVER_ERROR,
		statusMessage: t.value("errors.unknown_error"),
	});

};