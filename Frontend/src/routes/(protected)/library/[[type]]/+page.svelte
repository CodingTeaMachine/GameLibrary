<script lang="ts">
	import { http } from "$lib/api/http";
	import NoProviders from "$lib/compnents/library/NoProviders.svelte";
	import { auth } from "$lib/stores/authStore";
	import type { LibraryProvider } from "$lib/types/LibraryProvider";
	import { onMount } from "svelte";

	let libraryProviders: LibraryProvider[] = [];

	async function loadLibraryProviders() {
		try {
			var response = await http.get<LibraryProvider[]>("/api/LibraryProvider/List");
			libraryProviders = [...response.data];
		} catch (e) {
			console.error("Error loading library providers: ", e);
		}
	}

	onMount(() => {
		loadLibraryProviders();
	});
</script>

<div class="h-full">
	{#if $auth.isAuthenticated}
		{#if $auth.userSession?.ConnectedLibraryProviders.length === 0}
			<NoProviders {libraryProviders} />
		{:else}
			<div>All the providers</div>
			{#each $auth.userSession!.ConnectedLibraryProviders as LibraryProvider}
				<span>{LibraryProvider.Name}</span>
			{/each}
		{/if}
	{/if}
</div>
