<script setup lang="ts">

import { getStorefront } from "~/lib/constants/Storefront";
import type { Storefront } from "~/lib/domain/storefront/types/Storefront";
import StorefrontIcon from "~/components/custom/misc/StorefrontIcon.vue";
import { Badge } from "~/components/shadcn/ui/badge";


type Props = {
	availableOnStorefrontIds: number[],
	ownedOnStorefrontIds: number[]
}

const props = defineProps<Props>();

const availableOnStorefront = computed<Storefront[]>(
	() => (props.availableOnStorefrontIds?.map(id => getStorefront(id))?.filter(x => x !== undefined) ?? []).sort((a, b) => a.Name.localeCompare(b.Name)));

</script>

<template>
	<div class="flex gap-1 justify-start items-center">
		<div v-for="storefront in availableOnStorefront" :key="storefront.Id">
			<Badge :class="['rounded h-6', {'bg-primary/40': !ownedOnStorefrontIds.includes(storefront.Id)}]">
				<StorefrontIcon :StorefrontId="storefront.Id"/>
				{{ storefront.Name }}
			</Badge>

		</div>
	</div>
</template>

<style scoped>

</style>