import { isAxiosError, type AxiosError } from "axios";
import { readValidatedBody } from "#imports";

import { createHttp } from "~/server/utils/http";
import { t } from '~/server/utils/I18n';

import loginSchema from "~/server/utils/schemas/auth/LoginSchema";

import { HTTPStatusCode } from "~/lib/HTTPStatusCode";
import { formatZodIssuesToFormError } from "~/lib/ZodHelpers";

import { type TokenResponse } from "~/lib/domain/user/types/Login";
import { CookieNames } from "~/lib/constants/CookieNames";


export default defineEventHandler(async (event): Promise<void> => {
	const validatedBody = await readValidatedBody(event, body => loginSchema.safeParse(body));

	if (validatedBody.success === false) {
		throw createError({
			statusCode: HTTPStatusCode.BAD_REQUEST,
			data: formatZodIssuesToFormError(validatedBody.error.issues),
		});
	}
	
	try {
		const http = createHttp(event);
		const {data} = await http.post<TokenResponse>("login", validatedBody.data, {withCredentials: true});
		
		const accessTokenExpiry = new Date();
		accessTokenExpiry.setSeconds(accessTokenExpiry.getSeconds() + data.ExpiresIn);
		setCookie(event, CookieNames.AccessToken, data.AccessToken, { expires: accessTokenExpiry });

		const refreshTokenExpiry = new Date();
		refreshTokenExpiry.setMonth(refreshTokenExpiry.getMonth() + 1);
		setCookie(event, CookieNames.RefreshToken, data.RefreshToken, { httpOnly: true, expires: refreshTokenExpiry});
	} catch (error) {
		if (isAxiosError(error)) {
			const axiosError = error as AxiosError<ApiError>;
			
			throw createError({
				statusCode: axiosError.status,
				statusMessage: getErrorMessageFromAxiosError(axiosError)
			});
		}
		
		throw createError({
			statusCode: HTTPStatusCode.INTERNAL_SERVER_ERROR,
			statusMessage: t.value("errors.unknown_error"),
		});
	}

});

const getErrorMessageFromAxiosError = (error: AxiosError<ApiError>) => {
	if (error.status === HTTPStatusCode.UNAUTHORIZED) {
		return t.value("errors.pages.login.invalid_credentials");
	}

	return error.response?.data.message;
}