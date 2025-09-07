<script setup lang="ts">

	import NoConnectedLibraryProviders from "~/components/pages/library/NoConnectedLibraryProviders.vue";

	definePageMeta({
		middleware: ['library-type', 'auth']
	})

	const route = useRoute();
	const libraryProvider = computed(() => route.params.provider);
	
	const userStore = useUserStore();
	
</script>

<template>
	<NoConnectedLibraryProviders v-if="userStore.userSession?.ConnectedLibraryProviders.length === 0"/>
	
	<div v-else>
		
	</div>
</template>