import { deLocalizeUrl } from '$lib/paraglide/runtime';
import { auth } from '$lib/stores/authStore';

export const reroute = (request) => deLocalizeUrl(request.url).pathname;

auth.initialize();
