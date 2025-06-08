import axios, { AxiosError, type InternalAxiosRequestConfig } from 'axios'
import dotenv from 'dotenv';
import { get } from 'svelte/store';

import { auth, COOKIE_REFRESH_TOKEN } from '$lib/stores/authStore';
import { browser } from '$app/environment';
import { goto } from '$app/navigation';
import { Routes } from '$lib/routes';
import { StatusCodes } from './statusCodes';
import { getCookie } from '$lib/utils/cookie';


export type ApiError = {
	message: string;
	status: number;
	error: string;
	details: string[];
}

export { http };

const baseURL = `${import.meta.env.VITE_BE_PROTOCOLL}://${import.meta.env.VITE_BE_HOST}:${import.meta.env.VITE_BE_PORT}/`

const http = axios.create({
	baseURL,
	withCredentials: true,

});

http.interceptors.request.use(config => {
	const authState = get(auth);

	if (authState.accessToken !== null)
		config.headers.Authorization = `Bearer ${authState.accessToken}`;

	return config;
})


http.interceptors.response.use(
	response => response,
	async (error: AxiosError) => {

		const originalRequest = error.config!;

		if(error.response?.status === StatusCodes.UNAUTHORIZED && !originalRequest._retry) {
			originalRequest._retry = true;

			try {
				const refreshToken = getCookie(COOKIE_REFRESH_TOKEN);

				if(refreshToken === null)
					throw new Error();

				await auth.refreshAccessToken(refreshToken);

				const authState = get(auth);
				originalRequest.headers.Authorization = `Bearer ${authState.accessToken}`;

				return http(originalRequest);

			} catch (refreshError) {
				auth.logout();

				if(browser)
					goto(Routes.Login);

				return Promise.reject(refreshError);
			}

		}

		return Promise.reject(error);
	}
)