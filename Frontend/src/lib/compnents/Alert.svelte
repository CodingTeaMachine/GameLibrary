<script lang="ts">
    import type { Snippet } from 'svelte';
    import CircleAlertIcon from "@lucide/svelte/icons/circle-alert";
    
    import {Alert, AlertTitle, AlertDescription} from "$lib/shadcn/components/ui/alert";
	import { type AlertVariant } from "$lib/shadcn/components/ui/alert/index.js";
    
    type Props = {
        class: string,
        children: Snippet
        variant?: AlertVariant
        label: string
    } 
    
    let {class: className, children, variant = "default", label}: Props = $props();
    
</script>

<Alert {variant} class={className}>
    <CircleAlertIcon class="size-4" />
    <AlertTitle>{label}</AlertTitle>
    <AlertDescription>{@render children()}</AlertDescription>
</Alert>