<script lang="ts" module>
    import LifeBuoyIcon from "@lucide/svelte/icons/life-buoy";
    import SendIcon from "@lucide/svelte/icons/send";
    import HouseIcon from "@lucide/svelte/icons/house";
    import LibraryBigIcon from "@lucide/svelte/icons/library-big";
    import BoolAIcon from "@lucide/svelte/icons/book-a";
    import SteamIcon from "$lib/resources/icons/SteamIcon.svelte";

    import type { SidebarItem, UserData } from "$lib/types/sidebar";

    import { m } from '$lib/paraglide/messages'
    import { Routes } from "$lib/routes";

    const mainNav: SidebarItem[] = [
        {
            title: m["page_titles.home"](),
            url: Routes.Home,
            icon: HouseIcon,
            isActive: true
        },
        {
            title: m["page_titles.library"](),
            url: Routes.LibraryAll,
            icon: LibraryBigIcon,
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
        },
        {
            title: m["page_titles.feedback"](),
            url: Routes.Feedback,
            icon: SendIcon,
        },
    ]
    
    const userData: UserData = {
        name: "Mark Dekany",
        email: "codingteamachine@gmail.com",
        avatar: "",
    }
</script>

<script lang="ts">
    import NavAppbar from "./nav-appbar.svelte";
    import NavMain from "./nav-main.svelte";
    import NavSecondary from "./nav-secondary.svelte";
    import NavUser from "./nav-user.svelte";
    import * as Sidebar from "$lib/shadcn/components/ui/sidebar";
    import type { ComponentProps } from "svelte";
    import ThemeSwitcher from "$lib/compnents/ThemeSwitcher.svelte";
    import LanguageSwitcher from "$lib/compnents/LanguageSwitcher.svelte";

    let {ref = $bindable(null), ...restProps}: ComponentProps<typeof Sidebar.Root> = $props();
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
        <NavUser user={userData}/>
    </Sidebar.Footer>
</Sidebar.Root>
