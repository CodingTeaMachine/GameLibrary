import { z } from "zod";
import { m } from '$lib/paraglide/messages';

import { formConstants } from "$lib/constants/forms";
import { clearIfEmpty, passwordValidation } from "$lib/utils/zodHelpers";


export const registerSchema = z.object({
    username: z
        .string()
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
        .string()
        .max(formConstants.MAX_TEXT_LENGTH
        ).email(),
    
    password: passwordValidation,
    
    passwordRe: z.string(),
    
}).refine(data => data.password === data.passwordRe, {
    message: m['validation.password_re_doesnt_match'](),
    path: ["passwordRe"]
});

