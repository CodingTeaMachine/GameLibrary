import type { UserSession } from "~/lib/domain/user/types/UserSession";
import type { LoginData } from "~/lib/domain/user/types/Login";
import { CookieNames } from "~/lib/constants/CookieNames";
import { getStorefront } from "~/lib/constants/Storefront";

export const useUserStore = defineStore('user', () => {
	
	const { $api } = useNuxtApp();
	
	const userSession = ref<UserSession | null>(null);
	const isLoadingUserData = ref(true);
	const isUserDataFetched = computed(() => userSession.value !== null);
	
	async function login(loginData: LoginData) {
		await $api("/api/auth/login", { method: "POST", body: loginData});

		await fetchUser();
	}

	async function refresh(): Promise<void> {
		// using "api" here would result in infinite endpoint calling
		await $fetch("/api/auth/refresh", { method: "POST" });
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
			const {data: user} = await useAsyncData('user', () => $api<UserSession>("/api/auth/user", { method: "GET" }));
			
			if(user.value === undefined)
				return;
			
			userSession.value = user.value;

			userSession.value.ConnectedStorefronts = userSession.value.ConnectedStorefronts.map(s => getStorefront(s.Id)!);
			
		} catch (err) {
			userSession.value = null;
		}
	}
	
	function setUser(data: UserSession) {
		userSession.value = data;
	}

	return {
		userSession,
		isUserDataFetched,
		isLoadingUserData,
		fetchUser,
		login,
		refresh,
		logout,
		setUser
	};
})