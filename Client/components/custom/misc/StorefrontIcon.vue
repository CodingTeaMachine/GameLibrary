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

	<template v-if="storefront !== undefined && storefront.Icon !== undefined">
		<Icon v-if="typeof storefront.Icon === 'string'" :name="storefront.Icon as string"/>
		<component v-else :is="storefront.Icon"/>
	</template>
	<template v-else>
		<CircleQuestionMark/>
	</template>

</template>

<style scoped>

</style>