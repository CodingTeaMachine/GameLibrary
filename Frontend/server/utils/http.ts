import axios from 'axios'
import { getCookie, useRuntimeConfig } from "#imports";
import { CookieNames } from "~/lib/constants/CookieNames";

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
			const accessToken = getCookie(event, CookieNames.AccessToken);
			if (accessToken) {
				config.headers.set("Authorization", `Bearer ${accessToken}`);
			}
		}
		
		return config;
	})

	return http;
}