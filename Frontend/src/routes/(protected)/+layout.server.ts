import { COOKIE_ACCESS_TOKEN } from '$lib/stores/authStore';
import { redirect } from '@sveltejs/kit';
import type { LayoutServerLoad } from './$types';
import { StatusCodes } from '$lib/api/statusCodes';
import { Routes } from '$lib/routes';

export const load: LayoutServerLoad = async ({cookies}) => {
    const accessToken = cookies.get(COOKIE_ACCESS_TOKEN);

    if(!accessToken)
        throw redirect(StatusCodes.FOUND, Routes.Home);
}