<script setup lang="ts">
import { SidebarMenuButton } from "~/components/shadcn/ui/sidebar/index.js";
import ApplicationIcon from "assets/icons/ApplicationIcon.vue";

const { $i18n } = useNuxtApp();
</script>

<template>
	<SidebarMenuButton size="lg" as-child>
		<a href="#">
			<div
				class="flex aspect-square size-8 items-center justify-center rounded-lg bg-sidebar-primary text-sidebar-primary-foreground">
				<ApplicationIcon class="size-4"/>
			</div>
			<div class="grid flex-1 text-left text-sm leading-tight">
				<span class="truncate font-medium">{{ $i18n.t('app_title') }}</span>
			</div>
		</a>
	</SidebarMenuButton>
</template>
