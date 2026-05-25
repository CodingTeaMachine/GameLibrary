<script lang="ts" setup>
import { Toaster as Sonner } from "vue-sonner";

const colorMode = useColorMode();

type Props = {
	position?: "top-left" | "top-center" | "top-right" | "bottom-left" | "bottom-center" | "bottom-right",
	richColors?: boolean,
}

const props = withDefaults(defineProps<Props>(), {
	position: "top-right",
	richColors: false
});

</script>

<template>
	<Sonner
		class="toaster group"
		:position
		:richColors
		:theme="colorMode.value"
		:style="{
      '--normal-bg': 'var(--popover)',
      '--normal-text': 'var(--popover-foreground)',
      '--normal-border': 'var(--border)',

    }"
	/>
</template>

<style>
.toaster {
	[data-type="error"] {
		--normal-text: var(--destructive-foreground);
		--normal-border: var(--destructive);
	}
	
	[data-type="success"] {
		--normal-text: var(--constructive-foreground);
		--normal-border: var(--constructive);
	}

	[data-type="info"] {
		--normal-text: var(--info-foreground);
		--normal-border: var(--info);
	}

	div[data-description] {
		color: var(--foreground) !important;
	}
} 
</style>