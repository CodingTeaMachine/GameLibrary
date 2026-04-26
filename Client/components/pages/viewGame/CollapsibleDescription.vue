<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import { Button } from "~/components/shadcn/ui/button";

const props = defineProps<{
	text: string
	maxLines?: number
}>();

const maxLines = props.maxLines ?? 3;

const expanded = ref(false);
const isClamped = ref(false);
const contentRef = ref<HTMLElement | null>(null);

onMounted(() => {
	const el = contentRef.value;
	if (!el) return;
	// Check if content overflows the clamped height
	isClamped.value = el.scrollHeight > el.clientHeight;
});

const lineClampClass = computed(() => ({
	"line-clamp-3": !expanded.value && maxLines === 3,
	"line-clamp-4": !expanded.value && maxLines === 4,
	"line-clamp-5": !expanded.value && maxLines === 5,
	"line-clamp-none": expanded.value,
}));
</script>

<template>
	<div class="space-y-2">
		<p
			ref="contentRef"
			class="text-muted-foreground transition-all duration-300"
			:class="lineClampClass"
		>
			{{ text }}
		</p>

		<Button
			v-if="isClamped || expanded"
			variant="link"
			class="h-auto p-0 text-sm"
			@click="expanded = !expanded"
		>
			{{ expanded ? "Show less" : "Show more" }}
		</Button>
	</div>
</template>