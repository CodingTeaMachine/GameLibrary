<script lang="ts">
	import { auth } from '$lib/stores/authStore';

</script>


{#if $auth.isAuthenticated}

    {#if $auth.userSession?.ConnectedLibraryProviders.length === 0}
        <div>No providers yet!</div>
    {:else}
        <div>All the providers </div>
        {#each $auth.userSession!.ConnectedLibraryProviders as LibraryProvider}
            <span>{LibraryProvider.Name}</span>
        {/each}
    {/if}

{/if}


