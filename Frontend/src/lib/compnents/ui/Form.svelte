<script lang="ts" module>
	import type { ZodEffects, ZodObject } from "zod";
    
	type T = Record<string, unknown>;
	type X = ZodEffects<any> | ZodObject<any>;
</script>

<script lang="ts" generics="T extends Record<string, unknown>, X extends ZodEffects<any>">
	import { superForm } from 'sveltekit-superforms';
	import { zodClient } from "sveltekit-superforms/adapters";
	
	import type { SuperValidated } from 'sveltekit-superforms';
	import type { Snippet } from 'svelte';
	
	type Props = {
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
        invalidateAll = true, 
        schema = null,
        content,
        ...restProps
	}: Props = $props();

    const superformConfig = {
		dataType,
		invalidateAll,
    }
	
	if(schema !== null) {
	    //@ts-ignore
		superformConfig.validators = zodClient(schema);
    }
	
	export const superform = superForm(data, superformConfig);

	const { form, message: superformMessage, delayed, errors, allErrors, enhance } = superform;
    
	const message = $derived($superformMessage);
</script>

<form method="POST" use:enhance {...restProps}>
    {@render content({superform, form, message, errors, allErrors, delayed})}
</form>
