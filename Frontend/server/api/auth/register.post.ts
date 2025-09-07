import { isAxiosError, type AxiosError } from "axios";
import { readValidatedBody } from "#imports";

import registerSchema from "~/server/utils/schemas/auth/RegisterSchema";
import { createHttp } from "~/server/utils/http";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import { formatZodIssuesToFormError } from "~/lib/ZodHelpers";

export default defineEventHandler(async (event): Promise<void> => {
	const validatedBody = await readValidatedBody(event, body => registerSchema.safeParse(body));

	if (validatedBody.success === false) {
		throw createError({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			data: formatZodIssuesToFormError(validatedBody.error.issues),
		});
	}

	try {
		const http = createHttp(event);
		await http.post<void>("api/Auth/Register", validatedBody.data);
	} catch (error) {
		if (isAxiosError(error)) {
			const axiosError = error as AxiosError<ApiError>
			throw createError({
				statusCode: axiosError.status,
				statusMessage: axiosError.response?.data.message
			})
		}
	}

});