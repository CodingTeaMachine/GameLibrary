import { superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { fail } from '@sveltejs/kit';

import type { PageServerLoad, Actions } from './$types';

import { loginSchema } from "./schema";
import { goto } from "$app/navigation";
import { Routes } from "../../lib/routes";

export const prerender = false;




export const load: PageServerLoad = async (event) => {

    const form = await superValidate(zod(loginSchema));

    return { form };
};

export const actions = {
    default: async ({ request }) => {
        const form = await superValidate(request, zod(loginSchema));
        console.log(form);

        if (!form.valid)
            return fail(400, { form });
        
        //TODO: Login
        
        return goto(Routes.Home);
    }
} satisfies Actions;