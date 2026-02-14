<script setup lang="ts">

import {
	Breadcrumb,
	BreadcrumbItem,
	BreadcrumbLink,
	BreadcrumbList,
	BreadcrumbSeparator
} from "~/components/shadcn/ui/breadcrumb";

import { RouteNames} from "~/lib/Routes";
import {type Breadcrumb as BreadcrumbType} from '~/lib/types/ui/Breadcrumb'

const { $i18n } = useNuxtApp();

function getBreadcrumbParts(path: string): BreadcrumbType[] {

	//Get each segment in the path, filtering out the empty parts like '//' or the last '/'
	const segments = path
		.split('/')
		.filter(Boolean);

	//If no segments are present, we are on the home page
	if (segments.length === 0) return [RouteNames.home];

	//Map segment parts to breadcrumb labels.
	//If a segment cannot me mapped, we return unknown
	//@ts-ignore
	return segments.map(segment => RouteNames[segment] ?? RouteNames.unknown);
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
