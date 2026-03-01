import axios from 'axios'
import { useRuntimeConfig } from "#imports";
import { CookieNames } from "~/lib/constants/CookieNames";
import {getCookie, parseCookies} from 'h3'

export type ApiError = {
	message: string;
	status: number;
	error: string;
	details: string[];
}

export function createHttp(event?: any) {
	const config = useRuntimeConfig();

	const http = axios.create({
		baseURL: config.baseURL,
		withCredentials: true,
	});
	
	http.interceptors.request.use(config => {
		// Only set headers if event is provided (server-side)
		if (event) {
			const cookies = parseCookies(event);
			const accessToken = cookies[CookieNames.AccessToken];
			
			if(accessToken === undefined) {
				console.log("no accessToken", { accessToken, url: config.url });
			} else {
				console.log("has accessToken", { accessToken, url: config.url });
			}
			
			if (accessToken) {
				config.headers.set("Authorization", `Bearer ${accessToken}`);
			}
		} 
		
		return config;
	})

	http.interceptors.response.use(
		response => response,
		async error => {
			const originalRequest = error.config;
			if (error.response?.status === 401 && !originalRequest._retry) {
				originalRequest._retry = true;
				try {
					await axios.post('/api/auth/refresh', {}, { withCredentials: true });
					return http(originalRequest);
				} catch {
					// refresh failed, redirect to login
				}
			}
			return Promise.reject(error);
		}
	);

	return http;
}