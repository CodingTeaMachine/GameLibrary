import { z } from 'zod/v4'
import { t } from '~/server/utils/I18n'
import { formConstants } from "~/lib/constants/Forms";
import { clearIfEmpty } from "~/lib/ZodHelpers";
import { ZodErrorCodes } from "~/lib/types/Zod";

export default z.object({
	username: z
		.string()
		.min(1)
		.max(formConstants.MAX_TEXT_LENGTH),

	firstName: z
		.string()
		.max(formConstants.MAX_TEXT_LENGTH)
		.transform(clearIfEmpty)
		.optional(),

	lastName: z
		.string()
		.max(formConstants.MAX_TEXT_LENGTH)
		.transform(clearIfEmpty)
		.optional(),

	email: z
		.email()
		.min(1)
		.max(formConstants.MAX_TEXT_LENGTH),

	password: z.string()
		.min(formConstants.MIN_PASSWORD_LENGTH)
		.max(formConstants.MAX_TEXT_LENGTH)
		.superRefine((value, ctx) => {
			if (!/[A-Z]/.test(value)) {
				ctx.addIssue({
					code: ZodErrorCodes.Custom,
					message: t.value('validation.password.uppercase'),
				});
			}
			if (!/[a-z]/.test(value)) {
				ctx.addIssue({
					code: ZodErrorCodes.Custom,
					message: t.value('validation.password.lowercase'),
				});
			}
			if (!/[0-9]/.test(value)) {
				ctx.addIssue({
					code: ZodErrorCodes.Custom,
					message: t.value('validation.password.numeric'),
				});
			}
			if (!/[^A-Za-z0-9]/.test(value)) {
				ctx.addIssue({
					code: ZodErrorCodes.Custom,
					message: t.value('validation.password.special'),
				});
			}
		}),

	passwordRe: z.string(),

}).refine(data => data.password === data.passwordRe, {
	message: t.value('validation.password_re_doesnt_match'),
	path: ["passwordRe"]
});
