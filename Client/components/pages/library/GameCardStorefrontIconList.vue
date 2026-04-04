<script setup lang="ts">

import { StorefrontIcons } from "~/lib/constants/Storefront";

type Props = {
	StorefrontIdList: number[]
}

const props = defineProps<Props>();

</script>

<template>
	<div
		v-for="storefrontId in StorefrontIdList.slice(0, 4)"
		:key="storefrontId"
		class="bg-background/90 rounded-sm w-5 h-5 flex items-center justify-center"
	>
		<template v-if="storefrontId in StorefrontIcons">
			<Icon v-if="typeof StorefrontIcons[storefrontId] === 'string'"
			      :name="StorefrontIcons[storefrontId] as string"/>
			<Component v-else :is="StorefrontIcons[storefrontId]"/>
		</template>
		<template v-else>
			<span class="cursor-default">?</span>
		</template>
	</div>

	<div
		v-if="StorefrontIdList.length > 4"
		class="bg-background/90 rounded-sm w-5 h-5 flex items-center justify-center"
	>
		<Icon name="lucide-ellipsis"/>
	</div>
</template>

<style scoped>

</style>