import { z } from "zod/v4";
import { formConstants } from "$lib/constants/forms";
import { m } from "$lib/paraglide/messages";

export function clearIfEmpty(value: string) {
  return value.trim().length > 0 ? value : undefined;
}

export const passwordValidation = z.string()
	.min(formConstants.MIN_PASSWORD_LENGTH)
	.max(formConstants.MAX_TEXT_LENGTH)
	.superRefine((value, ctx) => {
		if (!/[A-Z]/.test(value)) {
			ctx.addIssue({
				code: z.ZodIssueCode.custom,
				message: m['validation.password.uppercase'](),
			});
		}
		if (!/[a-z]/.test(value)) {
			ctx.addIssue({
				code: z.ZodIssueCode.custom,
				message: m['validation.password.lowercase'](),
			});
		}
		if (!/[0-9]/.test(value)) {
			ctx.addIssue({
				code: z.ZodIssueCode.custom,
				message: m['validation.password.numeric'](),
			});
		}
		if (!/[^A-Za-z0-9]/.test(value)) {
			ctx.addIssue({
				code: z.ZodIssueCode.custom,
				message: m['validation.password.special'](),
			});
		}
	});