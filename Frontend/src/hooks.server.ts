import type { Handle } from "@sveltejs/kit";

import { paraglideMiddleware } from "$lib/paraglide/server";
import { setZodLocale } from "$lib/zod.config";

const handleParaglide: Handle = ({ event, resolve }) =>
	paraglideMiddleware(event.request, ({ request, locale }) => {
		event.request = request;

		setZodLocale(locale);

		return resolve(event, {
			transformPageChunk: ({ html }) => html.replace("%paraglide.lang%", locale),
		});
	});

export const handle: Handle = handleParaglide;
