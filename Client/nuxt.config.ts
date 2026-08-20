import tailwindcss from "@tailwindcss/vite";
import Icons from "unplugin-icons/rollup";

// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
	compatibilityDate: "2025-05-15",
	devtools: { enabled: true },
	modules: ["@nuxt/test-utils", "@nuxtjs/i18n", "shadcn-nuxt", "@nuxtjs/color-mode", "@nuxt/icon", "@pinia/nuxt", "@vueuse/nuxt", "unplugin-icons/nuxt"],
	css: [
		"~/assets/css/tailwind.css",
		"~/assets/css/app.css",
	],
	vite: {
		plugins: [
			tailwindcss(),
		],
		server: {
			allowedHosts: ["gamelibrary.local"],
		},
	},
	devServer: {
		host: "gamelibrary.local",
		port: 3000,
	},
	nitro: {
		rollupConfig: {
			// unplugin-icons/nuxt only registers for Vite/Webpack, so Nitro's rollup
			// build leaves `~icons/*` imports unresolved when server code pulls in a
			// module that imports them (e.g. ~/lib/constants/Storefront).
			plugins: [Icons({ compiler: "vue3" })],
		},
	},
	runtimeConfig: {
		baseURL: `${ process.env.VITE_BE_PROTOCOL }://${ process.env.VITE_BE_HOST }:${ process.env.VITE_BE_PORT }/`,
	},
	components: {
		dirs: [
			{ path: "~/components/shadcn/ui", pathPrefix: false, extensions: ["vue"], ignore: ["/**/index.vue"] },
		]
	},
	i18n: {
		strategy: "no_prefix",
		defaultLocale: "en",
		locales: [
			{ code: "en", iso: "en-US", file: "en.json", name: "English" },
			{ code: "hu", iso: "hu-HU", file: "hu.json", name: "Hungarian" },
		],
		compilation: {
			strictMessage: false
		},
		bundle: {
			optimizeTranslationDirective: false
		},
		experimental: {
			localeDetector: "localeDetector.ts"
		}
	},
	shadcn: {
		prefix: "shadcn-",
		componentDir: "./components/shadcn/ui"
	},
	colorMode: {
		classSuffix: "",
		storage: "localStorage",
		storageKey: "color-mode",
	},
	icon: {
		mode: "css",
		cssLayer: "base",
		customCollections: [
			{
				prefix: "flag",
				dir: "./assets/icons/flags",
			}
		]
	}
});