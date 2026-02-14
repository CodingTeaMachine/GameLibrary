<script setup lang="ts">
import {
	ChevronsUpDownIcon,
	LogOutIcon,
	BadgeCheckIcon,
} from "lucide-vue-next";

import {
	Avatar,
	AvatarFallback,
	AvatarImage,
} from "@/components/shadcn/ui/avatar";
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuLabel,
	DropdownMenuSeparator,
	DropdownMenuTrigger,
} from "@/components/shadcn/ui/dropdown-menu";
import {
	SidebarMenu,
	SidebarMenuButton,
	SidebarMenuItem,
	useSidebar,
} from "@/components/shadcn/ui/sidebar";
import { Routes } from "~/lib/Routes";
import type { UserSession } from "~/lib/domain/user/types/UserSession";
import { useUserStore } from "~/stores/UserStore";

const { isMobile } = useSidebar();
const { $i18n } = useNuxtApp();

const userStore = useUserStore();
const user = ref<UserSession | null>(userStore.userSession);

const displayName = computed<string>(() => {

	if (user.value === null) {
		return "";
	}

	if (user.value.FirstName || user.value.LastName)
		return `${ user.value.FirstName } ${ user.value.LastName }`.trim();

	return user.value.UserName;
});

const fallbackAvatar = computed<string>(() => {

	if (user.value === null) {
		return "?";
	}

	const { FirstName, LastName, UserName } = user.value;

	if (FirstName && LastName) {
		return FirstName[0]! + LastName[0]!;
	}

	if (FirstName) {
		return FirstName[0]!;
	}

	if (LastName) {
		return LastName[0]!;
	}

	const initials = UserName
		.split(" ")
		.map((seg: string) => seg[0])
		.filter(Boolean);

	return initials.length >= 2
		? initials[0]! + initials[initials.length - 1]!
		: initials[0] ?? "?";
});

async function logout() {
	await userStore.logout();
	await navigateTo(Routes.Home);
}

</script>

<template>
	<SidebarMenu>
		<SidebarMenuItem>
			<DropdownMenu>
				<DropdownMenuTrigger as-child>
					<SidebarMenuButton
						size="lg"
						class="data-[state=open]:bg-sidebar-accent data-[state=open]:text-sidebar-accent-foreground"
					>
						<Avatar class="h-8 w-8 rounded-lg">
							<AvatarImage v-if="user?.Avatar" :src="user.Avatar" :alt="displayName"/>
							<AvatarFallback class="rounded-lg">{{ fallbackAvatar }}</AvatarFallback>
						</Avatar>

						<div class="grid flex-1 text-left text-sm leading-tight">
							<span class="truncate font-medium">{{ displayName }}</span>
							<span class="truncate text-xs">{{ user?.Email }}</span>
						</div>

						<ChevronsUpDownIcon class="ml-auto size-4"/>

					</SidebarMenuButton>
				</DropdownMenuTrigger>
				<DropdownMenuContent
					class="w-[--reka-dropdown-menu-trigger-width] min-w-56 rounded-lg"
					:side="isMobile ? 'bottom' : 'right'"
					align="end"
					:side-offset="4"
				>
					<DropdownMenuLabel class="p-0 font-normal">
						<div class="flex items-center gap-2 px-1 py-1.5 text-left text-sm">

							<Avatar class="h-8 w-8 rounded-lg">
								<AvatarImage v-if="user?.Avatar" :src="user.Avatar" :alt="displayName"/>
								<AvatarFallback class="rounded-lg">{{ fallbackAvatar }}</AvatarFallback>
							</Avatar>

							<div class="grid flex-1 text-left text-sm leading-tight">
								<span class="truncate font-medium">{{ displayName }}</span>
								<span class="truncate text-xs">{{ user?.Email }}</span>
							</div>

						</div>
					</DropdownMenuLabel>

					<DropdownMenuSeparator/>

					<NuxtLink :to="Routes.Account">
						<DropdownMenuItem>
							<BadgeCheckIcon/>
							{{ $i18n.t("page_titles.account") }}
						</DropdownMenuItem>
					</NuxtLink>

					<DropdownMenuSeparator/>

					<DropdownMenuItem @click="logout">
						<LogOutIcon/>
						{{ $i18n.t("page_titles.logout") }}
					</DropdownMenuItem>

				</DropdownMenuContent>
			</DropdownMenu>
		</SidebarMenuItem>
	</SidebarMenu>

</template>
