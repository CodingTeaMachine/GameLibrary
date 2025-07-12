<script lang="ts">
	import LibraryBigIcon from "@lucide/svelte/icons/library-big";

	import { m } from "$lib/paraglide/messages";
	import type { LibraryProvider } from "$lib/types/LibraryProvider";
	import SteamBanner from "./SteamBanner.svelte";
	

	import {
		Card,
		CardHeader,
		CardContent,
		CardTitle,
	} from "$lib/shadcn/components/ui/card";

	type Props = {
		libraryProviders: LibraryProvider[];
	};

	let { libraryProviders }: Props = $props();

    const libraryProviderBanners = {
        Steam: SteamBanner
    } as const
</script>

<!-- <div class="flex h-full w-full items-center justify-center">
	<div class="flex flex-col items-center justify-center rounded-md bg-primary text-primary-foreground p-10">
		<div class="mb-3 text-xl">{m["pages.library.no-libraries-connected"]()}</div>
		<div>
			<div>Available library providers</div>
			<div class="flex flex-col">
				{#each libraryProviders as libraryProvider}
					{#if libraryProvider.Name in libraryProviderBanners}
                        <svelte:component this={libraryProviderBanners[libraryProvider.Name]}/>
                    {/if}
				{/each}
			</div>
		</div>
	</div>
</div> -->

<div
	class="flex min-h-full flex-col items-center justify-center gap-6 bg-muted p-6 md:p-10"
>
	<div class="flex w-full max-w-sm flex-col gap-6">
		<span class="flex items-center gap-2 self-center font-medium">
			<div class="flex size-6 items-center justify-center rounded-md bg-primary text-primary-foreground">
				<LibraryBigIcon class="size-4" />
			</div>

			{m["pages.library.no-libraries-connected"]()}
		</span>

		<div class="flex flex-col gap-4">
			<Card>
				<CardHeader class="text-center">
					<CardTitle class="text-xl">{m["pages.library.available-library-providers"]()}</CardTitle>
				</CardHeader>
				<CardContent>
					{#each libraryProviders as libraryProvider}
						{#if libraryProvider.Name in libraryProviderBanners}
							<svelte:component this={libraryProviderBanners[libraryProvider.Name]}/>
						{/if}
					{/each}
				</CardContent>
			</Card>
		</div>
	</div>
</div>
