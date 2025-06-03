<script lang="ts" module>
	import type { ZodEffects, ZodObject } from "zod";
    
	type T = Record<string, unknown>;
	type X = ZodEffects<any> | ZodObject<any>;
</script>

<script lang="ts" generics="T extends Record<string, unknown>, X extends ZodEffects<any>">
	import SuperDebug, { superForm } from 'sveltekit-superforms';
	import { zodClient } from "sveltekit-superforms/adapters";
	
	import type { SuperValidated } from 'sveltekit-superforms';
	import type { Snippet } from 'svelte';
	
	type Props = {
		class?: string,
		data: SuperValidated<T>,
        dataType?: 'form' | 'json',
        invalidateAll?: boolean,
        schema: X|null,
        content: Snippet<[{
			superform: typeof superform,
			form: typeof form,
			message: any,
			errors: typeof errors,
			allErrors: typeof allErrors,
			delayed: typeof delayed
		}]>
    }

	const {
		data, 
        dataType = 'form', 
        invalidateAll = false, 
        schema = null,
        content,
        ...restProps
	}: Props = $props();
	
	const superform = superForm(data, {
		dataType,
        invalidateAll,
        validators: schema ? zodClient(schema) : undefined
    });

	const { form, message: superformMessage, delayed, errors, allErrors, enhance } = superform;
    
	const message = $derived($superformMessage);
</script>

<form method="POST" use:enhance {...restProps}>
    {@render content({superform, form, message, errors, allErrors, delayed})}
</form>

<SuperDebug data={form}/>
