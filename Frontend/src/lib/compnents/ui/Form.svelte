<script lang="ts" module>
    import type { ZodObject } from "zod/v4";

    type T = Record<string, unknown>;
    type X = ZodObject<any>;
</script>

<script lang="ts" generics="T extends Record<string, unknown>, X extends ZodObject<any>">
    import { superForm } from 'sveltekit-superforms';
    import { zod4Client } from "sveltekit-superforms/adapters";

    import type { SuperValidated } from 'sveltekit-superforms';
    import type { Snippet } from 'svelte';

    type Props = {
		class?: string,
		data: SuperValidated<T>,
		dataType?: 'form' | 'json',
		invalidateAll?: boolean,
		schema: X | null,
		useClientSubmit?: boolean,
		onSubmit?(form: SuperValidated<T, any, T>): void,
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
		useClientSubmit = false,
		onSubmit,
		content,
		...restProps
    }: Props = $props();

    const superform = superForm(data, {
		dataType,
		invalidateAll,
		SPA: useClientSubmit,
		validators: schema ? zod4Client(schema) : undefined,
		onUpdate: ({form}) => {
			if(useClientSubmit && onSubmit)
				onSubmit(form);
		}
    });

    const { form, message: superformMessage, delayed, errors, allErrors, enhance } = superform;

    const message = $derived($superformMessage);
</script>

<form method="POST" use:enhance {...restProps}>
    {@render content({superform, form, message, errors, allErrors, delayed})}
</form>
