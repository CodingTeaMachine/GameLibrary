<script setup lang="ts">
import { CircleQuestionMark } from "lucide-vue-next";

import { getStorefront } from "~/lib/constants/Storefront";

type Props = {
	StorefrontId: number
}

const props = defineProps<Props>();

const storefront = computed(() => getStorefront(props.StorefrontId));
</script>

<template>

	<Component :is="storefront.Icon" v-if="storefront !== undefined && storefront.Icon !== undefined"/>
	<CircleQuestionMark v-else/>

</template>

<style scoped>

</style>