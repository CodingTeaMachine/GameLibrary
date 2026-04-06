<script setup lang="ts">
import { ref, watch } from "vue";
import { Input } from "~/components/shadcn/ui/input";
import { useDebounceFn } from "@vueuse/core";

const { $i18n } = useNuxtApp();
const model = defineModel<string>({ default: () => "" });

const localValue = ref<string>(model.value as string);

const debounceInterval = 300;
const emitDebounced = useDebounceFn((val: string) => {
	model.value = val;
}, debounceInterval);

watch(localValue, (val) => emitDebounced(val));

</script>

<template>
	<Input
		v-model="localValue"
		type="text"
		:placeholder="$i18n.t('pages.library.filter_fields.search_in_title')"
	/>
</template>