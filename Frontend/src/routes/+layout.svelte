<script lang="ts">
    import { ModeWatcher } from "mode-watcher";
    
    import { locales, localizeHref } from "$lib/paraglide/runtime";
    import { page } from "$app/state";
    
    import '../app.css';
    
    import AppSidebar from "$lib/shadcn/components/nav/app-sidebar.svelte";
    import { Separator } from "$lib/shadcn/components/ui/separator";
    import * as Breadcrumb from "$lib/shadcn/components/ui/breadcrumb";
    import * as Sidebar from "$lib/shadcn/components/ui/sidebar";
    import { getBreadcrumbParts } from "$lib/utils/breadcrumb";
    
    let {children} = $props();
    
    const breadcrumbParts = $derived.by(() => getBreadcrumbParts(page.url.pathname));
    
</script>


<ModeWatcher/>

<Sidebar.Provider>
    <AppSidebar/>
    <Sidebar.Inset>terms-of-service
        <header class="flex h-16 shrink-0 items-center gap-2">
            <div class="flex items-center gap-2 px-4">
                <Sidebar.Trigger class="-ml-1"/>
                <Separator orientation="vertical" class="mr-2 data-[orientation=vertical]:h-4"/>
                <Breadcrumb.Root>
                    <Breadcrumb.List>
                        {#each breadcrumbParts as breadcrumb, index}
                            <Breadcrumb.Item class="hidden md:block">
                                <Breadcrumb.Link href={breadcrumb.link}>{breadcrumb.label}</Breadcrumb.Link>
                            </Breadcrumb.Item>
                            {#if breadcrumbParts.length - 1 > index}
                                <Breadcrumb.Separator class="hidden md:block"/>
                            {/if}
                        {/each}
                    </Breadcrumb.List>
                </Breadcrumb.Root>
            </div>
        </header>
        <div class="flex flex-1 flex-col gap-4 p-4 pt-0">
            {@render children()}
        </div>
    </Sidebar.Inset>
</Sidebar.Provider>

<!--Generate all the localized pages on the server for faster load times-->
<div class="hidden">
    {#each locales as locale}
        <a href="{localizeHref(page.url.pathname, {locale})}">{locale}</a>
    {/each}
</div>


