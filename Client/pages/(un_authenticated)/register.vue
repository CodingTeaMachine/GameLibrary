<script setup lang="ts">
import { useForm } from "vee-validate";
import { toTypedSchema } from "@vee-validate/zod";
import { toast } from "vue-sonner";

import { Routes } from "~/lib/Routes";
import registerSchema from "~/server/utils/schemas/auth/RegisterSchema";

import { Button } from "~/components/shadcn/ui/button";
import { Toaster } from "~/components/shadcn/ui/sonner";
import { Card, CardContent, CardHeader, CardTitle, } from "~/components/shadcn/ui/card";
import FormTextInput from "~/components/custom/form-input/FormTextInput.vue";

import ApplicationIcon from "~/assets/icons/ApplicationIcon.vue";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";

definePageMeta({
	middleware: 'guest'
})

const { $i18n } = useNuxtApp();

const formSchema = toTypedSchema(registerSchema);
const form = useForm({ validationSchema: formSchema });
const errorHandler = useGenericErrorHandler(form);


const registerUser = form.handleSubmit(async (registerForm) => {
	try {
		await $fetch<void>("/api/auth/register", {
			method: "POST",
			body: registerForm,
		});

		toast.success(
			$i18n.t("validation.success"),
			{ description: $i18n.t("pages.register.successful_registration") }
		);
		
		form.resetForm();
	} catch (error) {
		errorHandler.handleError(error);
	}
});

</script>

<template>

	<Toaster/>


	<div class="flex min-h-full flex-col items-center justify-center gap-6 p-6 md:p-10">
		<div class="flex w-full max-w-sm flex-col gap-6 -mt-4">
			<NuxtLink :to="Routes.Home" class="flex items-center gap-2 self-center font-medium">
				<div class="flex h-6 w-6 items-center justify-center rounded-md bg-primary text-primary-foreground">
					<ApplicationIcon class="size-4"/>
				</div>
				{{ $i18n.t("app_title") }}
			</NuxtLink>
			<div class="flex flex-col gap-6">
				<Card>
					<CardHeader class="text-center">
						<CardTitle class="text-xl">
							{{ $i18n.t("pages.register.welcome") }}
						</CardTitle>
					</CardHeader>
					<CardContent>
						<form @submit.prevent="registerUser">
							<div class="grid gap-6 mb-3">

								<FormTextInput
									name="username"
									type="text"
									:validate-on-blur="!form.isFieldDirty"
									:label="$i18n.t('common.inputs.username')"
									:placeholder="$i18n.t('common.placeholders.username')"
									required
								/>

								<FormTextInput
									name="firstName"
									type="text"
									:validate-on-blur="!form.isFieldDirty"
									:label="$i18n.t('common.inputs.first_name')"
									:placeholder="$i18n.t('common.placeholders.first_name')"
								/>

								<FormTextInput
									name="lastName"
									type="text"
									:validate-on-blur="!form.isFieldDirty"
									:label="$i18n.t('common.inputs.last_name')"
									:placeholder="$i18n.t('common.placeholders.last_name')"
								/>

								<FormTextInput
									name="email"
									type="email"
									:validate-on-blur="!form.isFieldDirty"
									:label="$i18n.t('common.inputs.email')"
									:placeholder="$i18n.t('common.placeholders.email')"
									required
								/>

								<FormTextInput
									name="password"
									type="password"
									:validate-on-blur="!form.isFieldDirty"
									:label="$i18n.t('common.inputs.password')"
									:placeholder="$i18n.t('common.placeholders.password')"
									required
								/>

								<FormTextInput
									name="passwordRe"
									type="password"
									:validate-on-blur="!form.isFieldDirty"
									:label="$i18n.t('common.inputs.password_re')"
									:placeholder="$i18n.t('common.placeholders.password')"
									required
								/>

								<Button type="submit" class="w-full">{{ $i18n.t("common.phrases.register") }}</Button>
							</div>

							<div class="text-center text-sm">
								{{ $i18n.t("pages.register.already_have_an_account") }}
								<NuxtLink :to="Routes.Login" class="underline underline-offset-4">
									{{ $i18n.t("common.phrases.login") }}
								</NuxtLink>
							</div>

						</form>
					</CardContent>
				</Card>
				<div
					v-html="$i18n.t('pages.login.terms_and_service', {terms_link: Routes.TermsOfService, privacy_link: Routes.PrivacyPolicy} )"
					class="text-balance text-center text-xs text-muted-foreground [&_a]:underline [&_a]:underline-offset-4 [&_a]:hover:text-primary">
				</div>
			</div>

		</div>
	</div>
</template>
