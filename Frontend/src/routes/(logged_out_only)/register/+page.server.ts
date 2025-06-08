import { superValidate } from 'sveltekit-superforms';
import { zod4 } from 'sveltekit-superforms/adapters';
import { fail } from '@sveltejs/kit';

import { m } from "$lib/paraglide/messages";
import { http, type ApiError } from "$lib/api/http";

import type { PageServerLoad, Actions } from './$types';
import { registerSchema } from "./schema";
import axios from 'axios';

export const prerender = false;

export const load: PageServerLoad = async () => {

    const form = await superValidate(zod4(registerSchema));

    return { form };
};

export const actions = {
    default: async ({ request }) => {
        const form = await superValidate(request, zod4(registerSchema));
        
        if (!form.valid)
            return fail(400, { form });
        
        try {

            await http.post<void>("api/Auth/Register", form.data);

        } catch (error) {
            
            let message = m['common.error_messages.unknown_error']();

            if(axios.isAxiosError<ApiError>(error)){
                message = error.response?.data.details.join('\n') ?? m['common.error_messages.unknown_error']();
            }
           
            return fail(400, { form, message });
        }
        
        return { success: true };
    }
} satisfies Actions;