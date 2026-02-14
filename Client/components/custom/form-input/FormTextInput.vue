<script setup lang="ts">
import { FormControl, FormDescription, FormField, FormItem, FormLabel, FormMessage } from "~/components/shadcn/ui/form";
import { Input } from "~/components/shadcn/ui/input";
import type { TextInputProps } from "~/components/custom/input/Types";
import RequiredStar from "~/components/custom/input/RequiredStar.vue";

type Props = {
	name: string;
	description?: string;
	validateOnBlur?: boolean;
} & TextInputProps


const props = withDefaults(defineProps<Props>(), {
	type: "text",
	required: false,
	validateOnBlur: false
});

</script>

<template>
	<FormField v-slot="{ componentField }" :name :validateOnBlur>
		<FormItem>
			<FormLabel>
				{{ label }}
				<RequiredStar v-if="required" class="-ml-1"/>
			</FormLabel>
			<slot name="label-end" />
			<FormControl>
				<Input v-bind="componentField" :type :placeholder/>
			</FormControl>
			<FormDescription v-if="description">{{ description }}</FormDescription>
			<FormMessage />
		</FormItem>
	</FormField>
</template>
