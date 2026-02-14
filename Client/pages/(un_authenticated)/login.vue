<script setup lang="ts">
import { useForm } from "vee-validate";
import { toTypedSchema } from "@vee-validate/zod";
import { toast } from "vue-sonner";

import { Routes } from "~/lib/Routes";

import loginSchema from "~/server/utils/schemas/auth/LoginSchema";

import { Button } from "~/components/shadcn/ui/button";
import { Toaster } from "~/components/shadcn/ui/sonner";
import { Card, CardContent, CardHeader, CardTitle, } from "~/components/shadcn/ui/card";

import FormTextInput from "~/components/custom/form-input/FormTextInput.vue";

import ApplicationIcon from "~/assets/icons/ApplicationIcon.vue";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";
import { useUserStore } from "~/stores/UserStore";

definePageMeta({
	middleware: 'guest'
})

const userStore = useUserStore();

const { $i18n } = useNuxtApp();

const fromSchema = toTypedSchema(loginSchema);
const form = useForm({ validationSchema: fromSchema });
const errorHandler = useGenericErrorHandler(form);

const loginUser = form.handleSubmit(async (loginForm) => {
	try {
		await userStore.login(loginForm);
		
		toast.success($i18n.t("validation.success"), {
			description: $i18n.t("pages.login.successful_login")
		});

		form.resetForm();
		
		setTimeout(async () => 	await navigateTo(Routes.Home), 2000);
	} catch (e) {
		errorHandler.handleError(e);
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
							{{ $i18n.t("pages.login.welcome_back") }}
						</CardTitle>
					</CardHeader>
					<CardContent>
						<form @submit.prevent="loginUser">
							<div class="grid gap-6 mb-3">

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
								>
									<template #label-end>
										<NuxtLink :to="Routes.ForgotPassword"
												  class="ml-auto text-sm underline-offset-4 hover:underline">
											{{ $i18n.t("page_titles.forgot_password") }} ?
										</NuxtLink>
									</template>
								</FormTextInput>

								<Button type="submit" class="w-full">{{ $i18n.t("common.phrases.login") }}</Button>
							</div>

							<div class="text-center text-sm">
								{{ $i18n.t("pages.login.dont_have_an_account") }}
								<NuxtLink :to="Routes.Register" class="underline underline-offset-4">
									{{ $i18n.t("common.phrases.register") }}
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
