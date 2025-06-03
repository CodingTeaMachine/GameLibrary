declare namespace NodeJS {
	interface ProcessEnv {
		VITE_PORT: number;
		VITE_APP_URL: string;

		BE_PROTOCOLL: string;
		BE_HOST: string;
		BE_PORT: number;
	}
}