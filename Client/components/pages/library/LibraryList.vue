<script setup lang="ts">
import type { LibraryProviderId } from "~/lib/constants/LibraryProvider";

const { $i18n } = useNuxtApp();

type Props = {
	libraryProvider: LibraryProviderId
}

const props = defineProps<Props>();

</script>

<template>
	<ClientOnly>
		<div> Currently on: {{libraryProvider}} </div>
	</ClientOnly>
</template>