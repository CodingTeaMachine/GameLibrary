<script lang="ts">
    import { locales, getLocale, setLocale } from '$lib/paraglide/runtime';
    import { m } from "$lib/paraglide/messages";

    import {
        DropdownMenuItem,
        Root as DropdownMenuRoot,
        DropdownMenuTrigger,
        DropdownMenuContent,
        DropdownMenuGroup
    } from "$lib/shadcn/components/ui/dropdown-menu";
    import { buttonVariants } from "$lib/shadcn/components/ui/button";
    
    import EnFlagIcon from "$lib/resources/icons/flags/EnFlagIcon.svelte";
    import HuFlagIcon from "$lib/resources/icons/flags/HuFlagIcon.svelte";

    import type { Component } from "svelte";
    
    type LangSelection = {
        title: () => string,
        icon: Component
    }
    
    /**
     * Doing it this way still keeps the tree shaking, 
     * but if we just concatenated the string, we would lose that
     */
    const languages: {[key: string]: LangSelection} = {
        en: {
            title: m["languages.en"],
            icon: EnFlagIcon,
        },
        hu: {
            title: m["languages.hu"],
            icon: HuFlagIcon,
        } ,
    }
    
    const currentLocale = $derived<LangSelection>(languages[getLocale()]);

</script>

<div>
    <DropdownMenuRoot>
        <DropdownMenuTrigger class={`${buttonVariants({ variant: "outline", size: "default" })} w-full`}>
            {@const FlagComponent = currentLocale.icon}
            <FlagComponent />
            <span>{currentLocale.title()}</span>
        </DropdownMenuTrigger>
        <DropdownMenuContent class="w-56">
            <DropdownMenuGroup>
                {#each locales as locale}
                    <DropdownMenuItem onclick={() => setLocale(locale)}>
                        {@const FlagComponent = languages[locale].icon}
                        <FlagComponent />
                       <span>{languages[locale].title()}</span> 
                    </DropdownMenuItem>
                {/each}
            </DropdownMenuGroup>
        </DropdownMenuContent>
    </DropdownMenuRoot>
</div>