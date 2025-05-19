<script lang="ts">
import SunIcon from "@lucide/svelte/icons/sun";
import MoonIcon from "@lucide/svelte/icons/moon";
    
import {Button} from "$lib/shadcn/components/ui/button";
import {toggleMode} from "mode-watcher";


</script>

<Button onclick={toggleMode} variant="outline">

    <!--  Light mode icon  -->
    <SunIcon class="h-[1.2rem] w-[1.2rem] rotate-0 scale-100 transition-all dark:-rotate-90 dark:scale-0"/>

    <!--  Dark mode icon  -->
    <MoonIcon class="absolute h-[1.2rem] w-[1.2rem] rotate-90 scale-0 transition-all dark:rotate-0 dark:scale-100"/>
    
</Button>
