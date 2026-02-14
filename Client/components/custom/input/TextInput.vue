<script setup lang="ts">
import type { HTMLAttributes } from 'vue';
import { useVModel } from '@vueuse/core'

import { Input } from "~/components/shadcn/ui/input";
import { Label } from "~/components/shadcn/ui/label";
import RequiredStar from "~/components/custom/input/RequiredStar.vue";
import type { TextInputProps } from "~/components/custom/input/Types";

type Props = {
	defaultValue?: string,
	modelValue?: string,
	
	id?: HTMLAttributes['id'],
	class?: HTMLAttributes['class'],
} & TextInputProps;

const props = withDefaults(defineProps<Props>(), {
	type: 'text',
	required: false,
	defaultValue: '', 
});

const emits = defineEmits<{
	(e: 'update:modelValue', payload: string): void
}>()

const modelValue = useVModel(props, 'modelValue', emits, {
	passive: true,
	defaultValue: props.defaultValue,
})


</script>

<template>
	<div class="grid gap-2">
		<div class="flex items-center">
			<Label v-if="label" :html-for="id">
				{{label}}
				<RequiredStar v-if="required" />
			</Label>
			<slot name="label-end" />
		</div>
		<Input
			v-model="modelValue"
			:id
			:type
			:placeholder
			:required
		/>
	</div>
	
</template>

<style scoped>

</style>