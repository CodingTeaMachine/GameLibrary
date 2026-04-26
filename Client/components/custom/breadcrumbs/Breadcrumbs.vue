<script setup lang="ts">

import {
	Breadcrumb,
	BreadcrumbItem,
	BreadcrumbLink,
	BreadcrumbList,
	BreadcrumbSeparator
} from "~/components/shadcn/ui/breadcrumb";

import { RouteNames } from "~/lib/Routes";
import { type Breadcrumb as BreadcrumbType } from "~/lib/types/ui/Breadcrumb";

const { $i18n } = useNuxtApp();

const dynamicSegments: { pattern: RegExp; key: keyof typeof RouteNames }[] = [
	{ pattern: /^game$/, key: "view-game" },
];

function getBreadcrumbParts(path: string): BreadcrumbType[] {
	const segments = path.split("/").filter(Boolean);

	if (segments.length === 0) return [RouteNames.home];

	const result: BreadcrumbType[] = [];
	let i = 0;

	while (i < segments.length) {
		const segment = segments[i];

		// Check if this segment starts a dynamic route (e.g. 'game' followed by an ID)
		const dynamic = dynamicSegments.find(d => d.pattern.test(segment));

		if (dynamic) {
			result.push(RouteNames[dynamic.key]);
			i += 2; // Skip the segment and its ID
		} else {
			// @ts-ignore
			result.push(RouteNames[segment] ?? RouteNames.unknown);
			i++;
		}
	}

	return result;
}

const route = useRoute();

const breadcrumbParts = computed(() => getBreadcrumbParts(route.path));

</script>

<template>
    <Breadcrumb>
	<BreadcrumbList>
	    <template v-for="(breadcrumb, index) in breadcrumbParts" :key="breadcrumb.translationKey">

		<BreadcrumbItem class="hidden md:block">
		    <NuxtLink :to="breadcrumb.link">
			<BreadcrumbLink>
				{{ $i18n.t(breadcrumb.translationKey) ?? $i18n.t('unknown') }}
			</BreadcrumbLink>
		    </NuxtLink>
		</BreadcrumbItem>

		<BreadcrumbSeparator v-if="breadcrumbParts.length - 1 > index" class="hidden md:block"/>
	    </template>
	</BreadcrumbList>
    </Breadcrumb>
</template>
