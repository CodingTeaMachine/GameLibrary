<script lang="ts">
	import { auth } from '$lib/stores/authStore';
	import * as Sidebar from "$lib/shadcn/components/ui/sidebar/index.js";
    import type { SidebarItem } from "$lib/types/sidebar";
	import type { Component, ComponentProps } from "svelte";

	let {
		ref = $bindable(null),
		items,
		...restProps
	}: {
		items: SidebarItem[];
	} & ComponentProps<typeof Sidebar.Group> = $props();

	const displayedItems = $state<typeof items>([]);

	function getFilteredItems(isAuthenticated: boolean) {
		return  items.filter(item => {
			if(item.protected && !isAuthenticated)
				return false;

			return true;
		})
	}

	auth.subscribe(newState => {
		const filteredItems = getFilteredItems(newState.isAuthenticated);
		
		displayedItems.length = 0;
		filteredItems.forEach(item => displayedItems.push(item));
	})
</script>

<Sidebar.Group bind:ref {...restProps}>
	<Sidebar.GroupContent>
		<Sidebar.Menu>
			{#each items as item (item.title)}
				<Sidebar.MenuItem>
					<Sidebar.MenuButton size="sm">
						{#snippet child({ props })}
							<a href={item.url} {...props}>
								<item.icon />
								<span>{item.title}</span>
							</a>
						{/snippet}
					</Sidebar.MenuButton>
				</Sidebar.MenuItem>
			{/each}
		</Sidebar.Menu>
	</Sidebar.GroupContent>
</Sidebar.Group>
