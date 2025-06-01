import { superValidate, message } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { fail } from '@sveltejs/kit';

import { m } from '$lib/paraglide/messages';

import type { PageServerLoad, Actions } from './$types';
import { registerSchema } from "./schema";

export const prerender = false;




export const load: PageServerLoad = async (event) => {

    const form = await superValidate(zod(registerSchema));

    return { form };
};

export const actions = {
    default: async ({ request }) => {
        const form = await superValidate(request, zod(registerSchema));
        console.log(form);

        if (!form.valid)
            return fail(400, { form });
        
        //TODO: Register
        
        return {form, success: true};
    }
} satisfies Actions;