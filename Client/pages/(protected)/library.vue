<script setup lang="ts">

import NoConnectedStorefronts from "~/components/pages/library/NoConnectedStorefronts.vue";
import LibraryList from "~/components/pages/library/LibraryList.vue";

definePageMeta({
	middleware: ['auth']
})

//TOD: i18n
const { $i18n } = useNuxtApp();

const userStore = useUserStore();

</script>

<template>
	<NoConnectedStorefronts v-if="userStore.userSession!.ConnectedStorefronts.length === 0"/>
	<LibraryList v-else />
</template>