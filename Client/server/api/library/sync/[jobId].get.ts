import { CookieNames } from "~/lib/constants/CookieNames";

export default defineEventHandler(async (event) => {
	const jobId = getRouterParam(event, "jobId");
	const config = useRuntimeConfig();
	const cookies = parseCookies(event);
	const accessToken = cookies[CookieNames.AccessToken];

	const response = await fetch(`${ config.baseURL }api/storefront/sync/${ jobId }/progress`, {
		headers: {
			"Authorization": `Bearer ${ accessToken }`,
			"Accept": "text/event-stream",
		}
	});

	// Forward SSE headers to the client
	setResponseHeader(event, "Content-Type", "text/event-stream");
	setResponseHeader(event, "Cache-Control", "no-cache");
	setResponseHeader(event, "X-Accel-Buffering", "no");

	// Stream the response body directly to the client
	return sendStream(event, response.body!);
});