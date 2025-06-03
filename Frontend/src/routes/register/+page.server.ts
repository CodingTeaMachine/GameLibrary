import { superValidate, message } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { fail } from '@sveltejs/kit';

import type { PageServerLoad, Actions } from './$types';
import { registerSchema } from "./schema";
import { http } from "$lib/http";

export const prerender = false;

export const load: PageServerLoad = async (event) => {

    const form = await superValidate(zod(registerSchema));

    return { form };
};

export const actions = {
    default: async ({ request }) => {
        const form = await superValidate(request, zod(registerSchema));
        
        if (!form.valid)
            return fail(400, { form });
        
        try {
            await http
                .url("api/Auth/Register")
                .post(form.data);
        } catch (e) {
            console.log({e, data: form.data})
            return fail(400, { form });
        }
        
        return {form, success: true};
    }
} satisfies Actions;