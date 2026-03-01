import { type FormContext } from "vee-validate";
import { toast } from "vue-sonner";
import { FetchError } from 'ofetch';
import { type NuxtError, isNuxtError } from "#app";

import type { FormError } from "~/lib/types/Form";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";

import { t } from "~/server/utils/I18n";

export function useGenericErrorHandler(form: FormContext|null = null) {

	function handleError(error: unknown) {
		let statusCode: number | undefined;
		let statusMessage: string | undefined;
		let data: FormError | undefined;

		if (isNuxtError(error)) {
			const e = error as NuxtError<FormError>;
			statusCode = e.statusCode;
			statusMessage = e.statusMessage;
			data = e.data;
		} else if (error instanceof FetchError) {
			statusCode = error.response?.status;
			statusMessage = error.response?._data?.statusMessage ?? error.message;
			data = error.response?._data?.errors;
		} else {
			return;
		}

		if (!statusCode || statusCode < HTTPStatusCode.BAD_REQUEST) return;

		if (form && data !== undefined) {
			form.setErrors(data);
		}

		if (statusMessage) {
			toast.error(
				t.value("validation.error"),
				{ description: statusMessage }
			);
		}
	}
	
	return {
		handleError,
	}

}
