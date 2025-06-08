<script lang="ts">
	import { auth } from '$lib/stores/authStore';
	import * as Collapsible from "$lib/shadcn/components/ui/collapsible";
	import * as Sidebar from "$lib/shadcn/components/ui/sidebar";
	import ChevronRightIcon from "@lucide/svelte/icons/chevron-right";
	import type {SidebarItem} from "$lib/types/sidebar";

	type Props = {
		items: SidebarItem[]
	}
	
	let { items }: Props = $props();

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

<Sidebar.Group>
	<Sidebar.GroupLabel>Pages</Sidebar.GroupLabel>
	<Sidebar.Menu>
		{#each displayedItems as mainItem (mainItem.title)}
			<Collapsible.Root open={mainItem.isActive}>
				{#snippet child({ props })}
					<Sidebar.MenuItem {...props}>
						<Sidebar.MenuButton tooltipContent={mainItem.title}>
							{#snippet child({ props })}
								<a href={mainItem.url} {...props}>
									<mainItem.icon />
									<span>{mainItem.title}</span>
								</a>
							{/snippet}
						</Sidebar.MenuButton>
						{#if mainItem.children?.length}
							<Collapsible.Trigger>
								{#snippet child({ props })}
									<Sidebar.MenuAction
										{...props}
										class="data-[state=open]:rotate-90"
									>
										<ChevronRightIcon />
										<span class="sr-only">Toggle</span>
									</Sidebar.MenuAction>
								{/snippet}
							</Collapsible.Trigger>
							<Collapsible.Content>
								<Sidebar.MenuSub>
									{#each mainItem.children as subItem (subItem.title)}
										<Sidebar.MenuSubItem>
											<Sidebar.MenuSubButton href={subItem.url}>
												<subItem.icon />
												<span>{subItem.title}</span>
											</Sidebar.MenuSubButton>
										</Sidebar.MenuSubItem>
									{/each}
								</Sidebar.MenuSub>
							</Collapsible.Content>
						{/if}
					</Sidebar.MenuItem>
				{/snippet}
			</Collapsible.Root>
		{/each}
	</Sidebar.Menu>
</Sidebar.Group>
