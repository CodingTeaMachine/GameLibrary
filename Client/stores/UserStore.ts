import type { UserSession } from "~/lib/domain/user/types/UserSession";
import type { LoginData } from "~/lib/domain/user/types/Login";
import { api } from "~/lib/Api";
import { CookieNames } from "~/lib/constants/CookieNames";

export const useUserStore = defineStore('user', () => {
	const userSession = ref<UserSession | null>(null);
	const isLoadingUserData = ref(true);
	const isUserDataFetched = computed(() => userSession.value !== null);
	
	async function login(loginData: LoginData) {
		await api("/api/auth/login", { method: "POST", body: loginData});

		await fetchUser();
	}

	async function refresh(): Promise<void> {
		// using "api" here would result in infinite endpoint calling
		await $fetch("/api/auth/refresh", { method: "GET" });
	}

	async function logout() {
		await $fetch("/api/auth/logout", { method: "POST" });

		userSession.value = null;
	}

	async function fetchUser(force = false): Promise<void> {
		if (isUserDataFetched.value && !force) {
			return;
		}
		
		const accessToken = useCookie(CookieNames.AccessToken);

		if(accessToken.value === null) {
			return;
		}

		try {
			userSession.value = await api<UserSession>("/api/auth/user", { method: "GET" });
		} catch (err) {
			userSession.value = null;
		}
	}

	return {
		userSession,
		isUserDataFetched,
		isLoadingUserData,
		fetchUser,
		login,
		refresh,
		logout,
	};
})