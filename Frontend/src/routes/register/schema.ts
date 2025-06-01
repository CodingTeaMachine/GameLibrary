import { z } from "zod";
import { m } from '$lib/paraglide/messages';

import formConstants from "$lib/constants/forms";


const passwordValidation = z.string()
    .min(formConstants.MIN_PASSWORD_LENGTH)
    .regex(/[A-Z]/, m['validation.password.uppercase']())
    .regex(/[a-z]/, m['validation.password.lowercase']())
    .regex(/[0-9]/, m['validation.password.numeric']())
    .regex(/[^A-Za-z0-9]/, m['validation.password.special']());

export const registerSchema = z.object({
    firstName: z.string(),
    lastName: z.string(),
    email: z.string().email(),
    password: z.string().min(formConstants.MIN_PASSWORD_LENGTH),
    passwordRe: passwordValidation,
}).refine(data => data.password === data.passwordRe, {
    message: m['validation.password_re_doesnt_match'](),
    path: ["passwordRe"]
});

