import { setZodLocale } from "~/lib/ZodHelpers";

export default defineEventHandler(async (event) => {
	await setZodLocale(event.context.i18n!.locale);
});