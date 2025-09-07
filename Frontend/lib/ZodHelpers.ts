import { z } from 'zod/v4'
import type { $ZodIssue } from 'zod/v4/core';
import type { FormError } from "~/lib/types/Form";
import { setTranslator, type TranslationFunction } from "~/server/utils/I18n";
import { ZodErrorCodes } from "~/lib/types/Zod";

export function clearIfEmpty(value: string) {
	return value.trim().length > 0 ? value : undefined;
}

export function formatZodIssuesToFormError(errors: $ZodIssue[]): FormError {
	return errors.reduce((curr: FormError, error) => {
		if(error.path.length === 0)
			return curr;
		
		curr[error.path[0] as PropertyKey] = error.message;
		return curr;
	}, {} as FormError);
}

export async function setZodLocale(locale: string): Promise<void> {

	if(!(locale in z.locales))
		return;

	await loadLocale(locale);
}

async function loadLocale(locale: string) {
	const { default: localeToSet } = await import( /* @vite-ignore */ `zod/v4/locales/${locale}.js`);
	z.config(localeToSet());
}

export function setupZodValidationLocaleClient(translator: TranslationFunction) {
	z.config({
		customError: (iss) => {
			
			switch (iss.code) {
				case ZodErrorCodes.InvalidType: return iss.input === undefined ? translator('validation.required') : iss.message;
				case ZodErrorCodes.TooSmall: return translator('validation.too_small', { field: translator(`common.inputs.${String(iss.path![0])}`), min: iss.minimum });
				case ZodErrorCodes.TooBig: return translator('validation.too_big', { field: translator(`common.inputs.${String(iss.path![0])}`), max: iss.maximum });
				case ZodErrorCodes.Custom:
				default: return iss.message;
			}
		}
	})
}

