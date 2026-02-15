<script setup lang="ts">

	import NoConnectedStorefronts from "~/components/pages/library/NoConnectedStorefronts.vue";
	import LibraryList from "~/components/pages/library/LibraryList.vue";
	import type { StorefrontName } from "~/lib/constants/Storefront";

	definePageMeta({
		middleware: ['library-type', 'auth']
	})

	const route = useRoute();
	const storefront = computed(() => route.params.storefront as StorefrontName);
	
	const userStore = useUserStore();
	
</script>

<template>
	<NoConnectedStorefronts v-if="userStore.userSession?.ConnectedStorefronts.length === 0"/>
	<LibraryList v-else :storefront="storefront"/>
</template>