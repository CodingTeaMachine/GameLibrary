<script setup lang="ts">
import { SunIcon, MoonIcon } from "lucide-vue-next";

import { Button } from "~/components/shadcn/ui/button";

const colorMode = useColorMode();

function toggleMode() {
	switch (colorMode.value) {
		case 'dark': return colorMode.preference = 'light';
		case 'light': return colorMode.preference = 'dark';
	}
}

</script>

<template>
	<Button @click="toggleMode">
		<!--  Light mode icon  -->
		<SunIcon class="h-[1.2rem] w-[1.2rem] rotate-0 scale-100 transition-all dark:-rotate-90 dark:scale-0"/>

		<!--  Dark mode icon  -->
		<MoonIcon class="absolute h-[1.2rem] w-[1.2rem] rotate-90 scale-0 transition-all dark:rotate-0 dark:scale-100"/>
	</Button>
</template>
