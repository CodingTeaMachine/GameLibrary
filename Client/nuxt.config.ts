import tailwindcss from "@tailwindcss/vite";

// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
				compatibilityDate: "2025-05-15",
				devtools: { enabled: true },
				modules: ["@nuxt/test-utils", "@nuxtjs/i18n", "shadcn-nuxt", "@nuxtjs/color-mode", "@nuxt/icon", "@pinia/nuxt", "@vueuse/nuxt"],
				css: [
								"~/assets/css/tailwind.css",
								"~/assets/css/app.css",
				],
				vite: {
								plugins: [tailwindcss()],
								server: {
												allowedHosts: ["gamelibrary.local"],
								},
				},
				devServer: {
								host: "gamelibrary.local",
								port: 3000,
				},
				runtimeConfig: {
								baseURL: `${ process.env.VITE_BE_PROTOCOL }://${ process.env.VITE_BE_HOST }:${ process.env.VITE_BE_PORT }/` || "",
				},
				components: {
								dirs: [
												{ path: "~/components/ui", pathPrefix: false, extensions: ["vue"], ignore: ["/**/index.vue"] },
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
								componentDir: "./components/ui"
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