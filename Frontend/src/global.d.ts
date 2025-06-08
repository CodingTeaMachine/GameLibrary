declare namespace NodeJS {
	interface ProcessEnv {
		VITE_PORT: number;
		VITE_APP_URL: string;

		VITE_BE_PROTOCOLL: string;
		VITE_BE_HOST: string;
		VITE_BE_PORT: number;
	}
}