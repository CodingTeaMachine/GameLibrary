<script lang="ts" module>
	type T = Record<string, unknown>;
</script>

<script lang="ts" generics="T extends Record<string, unknown>">
	import { formFieldProxy } from 'sveltekit-superforms';

	import type { SuperForm, FormPathLeaves } from 'sveltekit-superforms';
	import type { HTMLInputAttributes } from "svelte/elements";

	import { Label } from "$lib/shadcn/components/ui/label/index.js";
	import { Input } from "$lib/shadcn/components/ui/input/index.js";

	type Props = {
		label: string,
		superform: SuperForm<T>,
		field: FormPathLeaves<T>,
		_class?: string,
	} & HTMLInputAttributes

	const {
		label = '',
		_class = '',
		field,
		name,
		superform,
		type,
		required = false,
		...inputProps
	}: Props = $props();


	const { value, errors, constraints } = formFieldProxy(superform, field);
	constraints.update(state => {
		const newState = {...state, pattern: undefined};
		return newState;
	});
</script>

<div class="flex flex-col gap-3">
	{#if label}
		<Label class="label" for={field}>
			{label}
			{#if required}
				<span class="-ml-1 text-destructive">*</span>
			{/if}
		</Label>
	{/if}
	<div class="control">
		<Input
			class={'input ' + _class}
			name={field}
			id={field}
			aria-invalid={$errors ? 'true' : undefined}
			placeholder={inputProps.placeholder}
			{type}
			bind:value={$value}
			{...$constraints}
		/>
	</div>
	{#if $errors}
		<div class="flex flex-col gap-1">
			{#each $errors as error}
				<p class="help text-red-500">{error}</p>
			{/each}
		</div>
	{/if}
</div>

