<script setup lang="ts">
import { getStorefront } from "~/lib/constants/Storefront";
import { type Storefront } from "~/lib/domain/storefront/types/Storefront";

const props = defineProps<{
	StorefrontIdList: number[]
}>();

const storefronts = computed<(Storefront | undefined)[]>(() => props.StorefrontIdList.slice(0, 4).map(id => getStorefront(id)));
</script>

<template>
	<div
		v-for="(storefront, index) in storefronts"
		:key="index"
		class="bg-background/90 rounded-sm w-5 h-5 flex items-center justify-center"
	>
		<template v-if="storefront">
			<Icon v-if="typeof storefront.Icon === 'string'" :name="storefront.Icon"/>
			<Component v-else :is="storefront.Icon"/>
		</template>
		<span v-else class="cursor-default">?</span>
	</div>

	<div
		v-if="StorefrontIdList.length > 4"
		class="bg-background/90 rounded-sm w-5 h-5 flex items-center justify-center"
	>
		<Icon name="lucide-ellipsis"/>
	</div>
</template>