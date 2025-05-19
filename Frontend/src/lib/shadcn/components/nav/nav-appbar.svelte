<script lang="ts">
    import CommandIcon from "@lucide/svelte/icons/command";

    import { m } from '$lib/paraglide/messages'

    const props = $props();

</script>

<a href="##" {...props}>
    <div class="bg-sidebar-primary text-sidebar-primary-foreground flex aspect-square size-8 items-center justify-center rounded-lg">
        <CommandIcon class="size-4"/>
    </div>
    <div class="grid flex-1 text-left text-sm leading-tight">
        <span class="truncate font-medium">{m.app_title()}</span>
    </div>
</a>