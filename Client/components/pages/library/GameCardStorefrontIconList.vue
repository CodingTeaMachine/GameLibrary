<script setup lang="ts">
import { getStorefront } from "~/lib/constants/Storefront";
import { CircleQuestionMark } from "lucide-vue-next";

const props = defineProps<{
	StorefrontIdList: number[]
}>();

const visibleStorefronts = computed(() => props.StorefrontIdList.slice(0, 4).map(id => getStorefront(id)!));
const overflowCount = computed(() => props.StorefrontIdList.length - 4);

</script>

<template>
	<div
		v-for="storefront in visibleStorefronts"
		:key="storefront.Id"
		class="bg-background/90 rounded-sm w-5 h-5 flex items-center justify-center"
	>
		<Component :is="storefront.Icon" v-if="storefront.Icon !== undefined"/>
		<CircleQuestionMark v-else/>
	</div>
	<div
		v-if="overflowCount > 0"
		class="bg-background/90 rounded-sm w-5 h-5 flex items-center justify-center"
	>
		<Icon name="lucide-ellipsis"/>
	</div>
</template>