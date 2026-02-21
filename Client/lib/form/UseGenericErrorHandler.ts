import { type FormContext } from "vee-validate";
import { toast } from "vue-sonner";
import { type NuxtError, isNuxtError } from "#app";

import type { FormError } from "~/lib/types/Form";
import { HTTPStatusCode } from "~/lib/HTTPStatusCode";

import { t } from "~/server/utils/I18n";

export function useGenericErrorHandler(form: FormContext|null = null) {
	
	function handleError(error: unknown) {
		
		if(isNuxtError(error) === false) {
			return;
		}
		
		const e = error as NuxtError<FormError>;

		if (e.statusCode === HTTPStatusCode.BAD_REQUEST) {

			if (form && e.data !== undefined) {
				form.setErrors(e.data);
			}

			if (e.statusMessage) {
				toast.error(
					t.value("validation.error"),
					{ description: e.statusMessage }
				);
			}
		}
	}
	
	return {
		handleError,
	}

}
