<script setup lang="ts">

import { StorefrontIcons } from "~/lib/constants/Storefront";

type Props = {
	StorefrontId: number
}

const props = defineProps<Props>();
</script>

<template>

	<template v-if="StorefrontId in StorefrontIcons">
		<Icon v-if="typeof StorefrontIcons[StorefrontId] === 'string'" :name="StorefrontIcons[StorefrontId] as string"/>
		<component v-else :is="StorefrontIcons[StorefrontId]"/>
	</template>


</template>

<style scoped>

</style>