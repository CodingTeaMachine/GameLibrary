import type { AxiosError } from "axios";
import { useGenericErrorHandler } from "~/server/utils/UseGenericErrorHandler";

export default defineEventHandler(async (event) => {
	const jobId = getRouterParam(event, "jobId");

	try {
		const http = createHttp(event);
		await http.delete(`/api/storefront/sync/${ jobId }`);
	} catch (error) {
		return sendError(event, useGenericErrorHandler(error as AxiosError<ApiError>));
	}
});