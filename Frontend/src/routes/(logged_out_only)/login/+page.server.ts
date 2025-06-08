import { superValidate } from 'sveltekit-superforms';
import { zod4 } from 'sveltekit-superforms/adapters';
import { fail, redirect } from '@sveltejs/kit';
import axios from 'axios';

import type { PageServerLoad, Actions } from './$types';

import { Routes } from "$lib/routes";
import { type ApiError } from '$lib/api/http';
import { m } from '$lib/paraglide/messages';

import { loginSchema } from "./schema";

import { auth } from '$lib/stores/authStore';
import { StatusCodes } from '$lib/api/statusCodes';

export const prerender = false;

export const load: PageServerLoad = async (event) => {

    const form = await superValidate(zod4(loginSchema));

    return { form };
};

// export const actions = {
//     default: async ({ request }) => {
//         const form = await superValidate(request, zod4(loginSchema));
        
//         if (!form.valid)
//             return fail(StatusCodes.BAD_REQUEST, { form });
        
//         let result;

//          try {

//             result = await auth.login(form.data.email, form.data.password);

//         } catch (error) {
            
//             let message = m['common.error_messages.unknown_error']();

//             if(axios.isAxiosError<ApiError>(error)){
//                 message = error.response?.data.details.join('\n') ?? m['common.error_messages.unknown_error']();
//             }
           
//             return fail(StatusCodes.BAD_REQUEST, { form, message });
//         }

//          if(result.success)
//                 redirect(StatusCodes.FOUND, Routes.Home);
//             else
//                 fail(400, {form, message: result.error});
//     }
// } satisfies Actions;