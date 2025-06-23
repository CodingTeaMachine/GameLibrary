<script lang="ts">
	import GalleryVerticalEndIcon from "@lucide/svelte/icons/gallery-vertical-end";

	import { Button } from "$lib/shadcn/components/ui/button/index.js";
	import {
		Card,
		CardHeader,
		CardContent,
		CardTitle,
	} from "$lib/shadcn/components/ui/card";
	import { m } from "$lib/paraglide/messages";
	import { Routes } from "$lib/routes";
	import Form from "$lib/compnents/ui/Form.svelte";
	import TextInput from "$lib/compnents/ui/TextInput.svelte";
	import Alert from "$lib/compnents/Alert.svelte";

	import type { PageProps } from "./$types";
	import { loginSchema } from "./schema";
	import {
		setError,
		setMessage,
		type SuperValidated,
	} from "sveltekit-superforms";
	import axios from "axios";
	import type { ApiError } from "$lib/api/http";
	import { auth } from "$lib/stores/authStore";
	import { goto } from "$app/navigation";

	let { data, form }: PageProps = $props();

	async function handleLogin(
		form: SuperValidated<{ email: string; password: string }>,
	) {
		if (!form.valid) return;

		try {
			const result = await auth.login(form.data.email, form.data.password);

			if(result.success === true) {
				goto(Routes.Home);
			} else {
				setError(form, result.error ?? "");
			}

		} catch (error) {
			let message = m["common.error_messages.unknown_error"]();

			if (axios.isAxiosError<ApiError>(error)) {
				message =
					error.response?.data.details.join("\n") ??
					m["common.error_messages.unknown_error"]();
			}

			setMessage(form, message);
		}
	}
</script>

<div
	class="flex min-h-full flex-col items-center justify-center gap-6 bg-muted p-6 md:p-10"
>
	<div class="flex w-full max-w-sm flex-col gap-6">
		<a
			href={Routes.Home}
			class="flex items-center gap-2 self-center font-medium"
		>
			<div
				class="flex size-6 items-center justify-center rounded-md bg-primary text-primary-foreground"
			>
				<!--TODO: replace with project icon-->
				<GalleryVerticalEndIcon class="size-4" />
			</div>
			Game Library
		</a>

		<div class="flex flex-col gap-4">
			<Card>
				<CardHeader class="text-center">
					<CardTitle class="text-xl"
						>{m["pages.register.welcome"]()}</CardTitle
					>
				</CardHeader>
				<CardContent>
					{#if form?.message}
						<Alert
							class="mb-3"
							label={m["validation.error"]() + "!"}
							variant="destructive">{form?.message}</Alert
						>
					{/if}

					<Form
						data={data.form}
						schema={loginSchema}
						useClientSubmit
						onSubmit={handleLogin}
					>
						{#snippet content({ superform })}
							<div class="mb-4 grid gap-6">
								<TextInput
									{superform}
									type="email"
									field="email"
									label={m["common.inputs.email"]()}
									placeholder={m[
										"common.placeholders.email"
									]()}
								/>

								<TextInput
									{superform}
									type="password"
									field="password"
									label={m["common.inputs.password"]()}
								/>

								<Button type="submit" class="w-full"
									>{m["common.phrases.login"]()}</Button
								>
							</div>

							<div class="text-center text-sm">
								{m["pages.login.dont_have_an_account"]()}
								<a
									href={Routes.Register}
									class="underline underline-offset-4"
								>
									{m["common.phrases.register"]()}
								</a>
							</div>
						{/snippet}
					</Form>
				</CardContent>
			</Card>
			<div
				class="text-center text-xs text-balance text-muted-foreground *:[a]:underline *:[a]:underline-offset-4 *:[a]:hover:text-primary"
			>
				{@html m["pages.login.terms_and_service"]({
					terms_link: Routes.TermsOfService,
					privacy_link: Routes.PrivacyPolicy,
				})}
			</div>
		</div>
	</div>
</div>
