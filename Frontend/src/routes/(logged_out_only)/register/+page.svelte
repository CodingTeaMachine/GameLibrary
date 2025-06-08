<script lang="ts">
	import type { PageProps } from './$types';
	
	import GalleryVerticalEndIcon from "@lucide/svelte/icons/gallery-vertical-end";

	import { Button } from "$lib/shadcn/components/ui/button/index.js";
	import {Card, CardHeader, CardTitle, CardContent} from "$lib/shadcn/components/ui/card/index.js";
	import { m } from "$lib/paraglide/messages";
	import { Routes } from "$lib/routes";
	import Alert from "$lib/compnents/Alert.svelte";
	import Form from "$lib/compnents/ui/Form.svelte";
	import TextInput from "$lib/compnents/ui/TextInput.svelte";
	import { registerSchema } from "./schema";
	
	let { data, form }: PageProps = $props();
	
</script>

<div class="bg-muted flex min-h-full flex-col items-center justify-center gap-6">
	<div class="flex w-full max-w-sm flex-col gap-6">
		<a href={Routes.Home} class="flex items-center gap-2 self-center font-medium">
			<div class="bg-primary text-primary-foreground flex size-6 items-center justify-center rounded-md">
				<!--TODO: replace with project icon-->
				<GalleryVerticalEndIcon class="size-4" />
			</div>
			Game Library
		</a>

		<div class="flex flex-col gap-4">
			<Card>
				<CardHeader class="text-center">
					<CardTitle class="text-xl">{m["pages.register.welcome"]()}</CardTitle>
				</CardHeader>
				<CardContent>

					{#if form?.success}
						<Alert class="mb-3" label={m['validation.success']() + '!'} variant="constructive">{m['pages.register.successful_registration']()}</Alert>
					{:else if form?.message}
						<Alert class="mb-3" label={m['validation.error']() + '!'} variant="destructive">{form?.message}</Alert>
					{/if}
		
					<Form data={data.form} schema={registerSchema} class="grid gap-6 mb-4">

						{#snippet content({superform})}
						
							<TextInput
								type="text"
								{superform}
								field="username"
								label={m['common.inputs.username']()}
								required
							/>
							
							<TextInput
								type="text"
								{superform}
								field="firstName"
								label={m['common.inputs.first_name']()}
								placeholder={m['common.placeholders.first_name']()}
							/>
					
							<TextInput
								type="text"
								{superform}
								field="lastName"
								label={m['common.inputs.last_name']()}
								placeholder={m['common.placeholders.last_name']()}
							/>
					
							<TextInput
								type="email"
								{superform}
								field="email"
								label={m['common.inputs.email']()}
								placeholder={m['common.placeholders.email']()}
								required
							/>
					
							<TextInput
								type="password"
								{superform}
								field="password"
								label={m['common.inputs.password']()}
								required
							/>
					
							<TextInput
								type="password"
								{superform}
								field="passwordRe"
								label={m['common.inputs.password_re']()}
								required
							/>
					
							<Button type="submit" class="w-full">{m['common.phrases.register']()}</Button>
						{/snippet}
					</Form>

					<div class="text-center text-sm">
						{m['pages.register.already_have_an_account']()}
						<a href={Routes.Login} class="underline underline-offset-4"> {m['common.phrases.login']()} </a>
					</div>
				</CardContent>
			</Card>
			<div class="text-muted-foreground *:[a]:hover:text-primary *:[a]:underline *:[a]:underline-offset-4 text-balance text-center text-xs">
				{@html m['pages.login.terms_and_service']({
					terms_link: Routes.TermsOfService,
					privacy_link: Routes.PrivacyPolicy
				})}
			</div>
		</div>
	</div>
</div>
