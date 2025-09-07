<script setup lang="ts">

	definePageMeta({
		middleware: ['library-type', 'auth']
	})

	const route = useRoute();
	const libraryProvider = computed(() => route.params.provider);
	
</script>

<template>

</template>