<script setup lang="ts">

	import NoConnectedLibraryProviders from "~/components/pages/library/NoConnectedLibraryProviders.vue";
	import LibraryList from "~/components/pages/library/LibraryList.vue";
	import type { LibraryProviderName } from "~/lib/constants/LibraryProvider";

	definePageMeta({
		middleware: ['library-type', 'auth']
	})

	const route = useRoute();
	const libraryProvider = computed(() => route.params.provider as LibraryProviderName);
	
	const userStore = useUserStore();
	
</script>

<template>
	<NoConnectedLibraryProviders v-if="userStore.userSession?.ConnectedLibraryProviders.length === 0"/>
	<LibraryList v-else :library-provider="libraryProvider"/>
</template>