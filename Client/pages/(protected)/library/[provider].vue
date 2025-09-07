<script setup lang="ts">

	definePageMeta({
		middleware: 'auth'
	})

	const route = useRoute();
	const libraryProvider = computed(() => route.params.provider);
	
</script>

<template>

</template>