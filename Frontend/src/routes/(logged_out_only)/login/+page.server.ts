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