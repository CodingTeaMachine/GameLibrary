<script setup lang="ts">

import {
	Breadcrumb,
	BreadcrumbItem,
	BreadcrumbLink,
	BreadcrumbList,
	BreadcrumbSeparator
} from "~/components/shadcn/ui/breadcrumb";
import { useBreadcrumbStore } from "~/stores/BreadcrumbStore";

const breadcrumbStore = useBreadcrumbStore();


</script>

<template>
    <Breadcrumb>
	<BreadcrumbList>
		<template v-for="(breadcrumb, index) in breadcrumbStore.breadcrumbs" :key="breadcrumb.label">

		<BreadcrumbItem class="hidden md:block">
		    <NuxtLink :to="breadcrumb.link">
			<BreadcrumbLink>
				{{ breadcrumb.label }}
			</BreadcrumbLink>
		    </NuxtLink>
		</BreadcrumbItem>

			<BreadcrumbSeparator v-if="breadcrumbStore.breadcrumbs.length - 1 > index" class="hidden md:block"/>
	    </template>
	</BreadcrumbList>
    </Breadcrumb>
</template>
