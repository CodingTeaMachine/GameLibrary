
/// <reference types="vite/client" />

type ImportMetaEnv = {
	VITE_PORT: number;
	VITE_APP_URL: string;

	VITE_BE_PROTOCOL: string;
	VITE_BE_HOST: string;
	VITE_BE_PORT: number;
}

interface ImportMeta {
	env: ImportMetaEnv;
}