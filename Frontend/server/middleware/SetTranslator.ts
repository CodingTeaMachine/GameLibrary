import { setTranslator } from "~/server/utils/I18n";

export default defineEventHandler(async (event) => {
	const t = await useTranslation(event);
	setTranslator(t);
});