<script lang="ts">
	import { BadgeCheckIcon, ChevronsUpDownIcon, LogOutIcon, Mouse } from "@lucide/svelte";

	import * as Avatar from "$lib/shadcn/components/ui/avatar/index.js";
	import * as DropdownMenu from "$lib/shadcn/components/ui/dropdown-menu/index.js";
	import * as Sidebar from "$lib/shadcn/components/ui/sidebar/index.js";
	
	import { useSidebar } from "$lib/shadcn/components/ui/sidebar/index.js";
	import { m } from "$lib/paraglide/messages";
    import { auth, type GetUserResponse } from "$lib/stores/authStore";

	type Props = {
		user: GetUserResponse
	}
	
	let { user }: Props = $props();

	const sidebar = useSidebar();

	const displayName = $derived.by(() => {
		if(user.firstName || user.lastName)
			return `${user.firstName} ${user.lastName}`.trim();

		return user.userName;
	});
	
	const fallbackAvatar = $derived.by(() => {
		const { firstName, lastName, userName } = user;

		if (firstName && lastName)
			return firstName[0] + lastName[0];

		if (firstName)
			return firstName[0];

		if (lastName)
			return lastName[0];

		const initials = userName
			.split(" ")
			.map(seg => seg[0])
			.filter(Boolean);

		return initials.length >= 2
			? initials[0] + initials[initials.length - 1]
			: initials[0] ?? "?";
	});

	function handleLogout(event: MouseEvent) {
		auth.logout();
	}
	
</script>

<Sidebar.Menu>
	<Sidebar.MenuItem>
		<DropdownMenu.Root>
			<DropdownMenu.Trigger>
				{#snippet child({ props })}
					<Sidebar.MenuButton
						{...props}
						size="lg"
						class="data-[state=open]:bg-sidebar-accent data-[state=open]:text-sidebar-accent-foreground"
					>
						<Avatar.Root class="size-8 rounded-lg">
							<Avatar.Image src={user.avatar} alt={displayName} />
							<Avatar.Fallback class="rounded-lg">{fallbackAvatar}</Avatar.Fallback>
						</Avatar.Root>
						<div class="grid flex-1 text-left text-sm leading-tight">
							<span class="truncate font-medium">{displayName}</span>
							<span class="truncate text-xs">{user.email}</span>
						</div>
						<ChevronsUpDownIcon class="ml-auto size-4" />
					</Sidebar.MenuButton>
				{/snippet}
			</DropdownMenu.Trigger>
			<DropdownMenu.Content
				class="w-(--bits-dropdown-menu-anchor-width) min-w-56 rounded-lg"
				side={sidebar.isMobile ? "bottom" : "right"}
				align="end"
				sideOffset={4}
			>
				<DropdownMenu.Label class="p-0 font-normal">
					<div class="flex items-center gap-2 px-1 py-1.5 text-left text-sm">
						<Avatar.Root class="size-8 rounded-lg">
							<Avatar.Image src={user.avatar} alt={displayName} />
							<Avatar.Fallback class="rounded-lg">{fallbackAvatar}</Avatar.Fallback>
						</Avatar.Root>
						<div class="grid flex-1 text-left text-sm leading-tight">
							<span class="truncate font-medium">{displayName}</span>
							<span class="truncate text-xs">{user.email}</span>
						</div>
					</div>
				</DropdownMenu.Label>
				<DropdownMenu.Separator />
				<DropdownMenu.Group>
					<DropdownMenu.Item>
						<BadgeCheckIcon />
						{m["page_titles.account"]()}
					</DropdownMenu.Item>
				</DropdownMenu.Group>
				<DropdownMenu.Separator />
				<DropdownMenu.Item onclick={handleLogout}>
					<LogOutIcon />
					{m["page_titles.logout"]()}
				</DropdownMenu.Item>
			</DropdownMenu.Content>
		</DropdownMenu.Root>
	</Sidebar.MenuItem>
</Sidebar.Menu>
