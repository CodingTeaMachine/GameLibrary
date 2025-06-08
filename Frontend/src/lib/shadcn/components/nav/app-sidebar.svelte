<script lang="ts" module>
    import LifeBuoyIcon from "@lucide/svelte/icons/life-buoy";
    import SendIcon from "@lucide/svelte/icons/send";
    import HouseIcon from "@lucide/svelte/icons/house";
    import LibraryBigIcon from "@lucide/svelte/icons/library-big";
    import BoolAIcon from "@lucide/svelte/icons/book-a";
    import SteamIcon from "$lib/resources/icons/SteamIcon.svelte";

    import type { SidebarItem } from "$lib/types/sidebar";

    import { m } from '$lib/paraglide/messages'
    import { Routes } from "$lib/routes";

    const mainNav: SidebarItem[] = [
        {
            title: m["page_titles.home"](),
            url: Routes.Home,
            icon: HouseIcon,
            isActive: true,
            protected: false,
        },
        {
            title: m["page_titles.library"](),
            url: Routes.LibraryAll,
            icon: LibraryBigIcon,
            protected: true,
            children: [
                {
                    title: m["page_titles.library_subpages.all"](),
                    url: Routes.LibraryAll,
                    icon: BoolAIcon,
                },
                {
                    title: m["brands.steam"](),
                    url: Routes.LibrarySteam,
                    icon: SteamIcon,
                }
            ]
        }
    ]
    
    const secondaryNav: SidebarItem[] = [
        {
            title: m["page_titles.support"](),
            url: Routes.Support,
            icon: LifeBuoyIcon,
            protected: false,
        },
        {
            title: m["page_titles.feedback"](),
            url: Routes.Feedback,
            icon: SendIcon,
            protected: false,
        },
    ]

</script>

<script lang="ts">
    import { type ComponentProps } from "svelte";

    import { auth, type GetUserResponse } from "$lib/stores/authStore";

    import * as Sidebar from "$lib/shadcn/components/ui/sidebar";
    import ThemeSwitcher from "$lib/compnents/ThemeSwitcher.svelte";
    import LanguageSwitcher from "$lib/compnents/LanguageSwitcher.svelte";
    
    import NavAppbar from "./nav-appbar.svelte";
    import NavMain from "./nav-main.svelte";
    import NavSecondary from "./nav-secondary.svelte";
    import NavUser from "./nav-user.svelte";
    import { Button } from "$lib/shadcn/components/ui/button";


    let {ref = $bindable(null), ...restProps}: ComponentProps<typeof Sidebar.Root> = $props();

    let user = $state<GetUserResponse|null>(null);

    auth.subscribe(async (state) => {
        if(state.isAuthenticated){
            user = await auth.getUser();
        }
    });

</script>

<Sidebar.Root bind:ref variant="inset" {...restProps}>
    <Sidebar.Header>
        <Sidebar.Menu>
            <Sidebar.MenuItem>
                <Sidebar.MenuButton size="lg">
                    {#snippet child({props})}
                        <NavAppbar {...props}/>
                    {/snippet}
                </Sidebar.MenuButton>
            </Sidebar.MenuItem>
        </Sidebar.Menu>
    </Sidebar.Header>
    <Sidebar.Content>
        <NavMain items={mainNav}/>
        
        <NavSecondary items={secondaryNav} class="mt-auto"/>
        
        <div class="grid grid-cols-2 gap-3">
            <ThemeSwitcher/>
            <LanguageSwitcher/>
        </div>
        
    </Sidebar.Content>
    <Sidebar.Footer>
        {#if $auth.isAuthenticated && user !== null}
            <NavUser {user}/>
        {:else}
            <Button href={Routes.Login}>{m['common.phrases.login']()}</Button>
        {/if}
    </Sidebar.Footer>
</Sidebar.Root>
