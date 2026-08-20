<script setup lang="ts">
import { useForm } from "vee-validate";
import { toTypedSchema } from "@vee-validate/zod";

import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from "~/components/shadcn/ui/dialog";
import { StorefrontConnectSchema } from "~/server/utils/schemas/storefront/connect";
import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";
import FormTextInput from "~/components/custom/form-input/FormTextInput.vue";
import { Button } from "~/components/shadcn/ui/button";
import { EpicGamesLoginEventBus, EventType } from "~/lib/events/EpicGamesLoginEventBus";
import type { UnsubscribeMethod } from "~/lib/events/EventBus";

const { $api } = useNuxtApp();

const formSchema = toTypedSchema(StorefrontConnectSchema);
const form = useForm({ validationSchema: formSchema });
const errorHandler = useGenericErrorHandler(form);

const isDialogOpen = ref(false);

const loginEpicGames = form.handleSubmit(async (codeForm) => {
	try {

		await useApi("/api/storefront/epic-games/connect", {
			method: "POST",
			body: { code: codeForm.code }
		});

		closeDialog();
	} catch (e) {
		errorHandler.handleError(e);
	}
});

const openDialog = () => isDialogOpen.value = true;
const closeDialog = () => isDialogOpen.value = false;

let eventBusUnsubscribe: null | UnsubscribeMethod = null;

onMounted(() => {
	eventBusUnsubscribe = EpicGamesLoginEventBus.subscribe(EventType.OPEN_LOGIN_CODE_DIALOG, openDialog);
});

onUnmounted(() => {
	if (typeof eventBusUnsubscribe === "function") {
		eventBusUnsubscribe();
	}
});

</script>

<template>
	<Dialog v-model:open="isDialogOpen">
		<DialogContent>
			<DialogHeader>
				<DialogTitle>Epic Games Token</DialogTitle>
				<DialogDescription>In the page that epic games redirects you to, there is a "authorizationCode" field.
					Copy and paste that Code into the input below.
				</DialogDescription>

				<form @submit.prevent="loginEpicGames" class="flex flex-col gap-2">
					<FormTextInput
						name="code"
						type="text"
						:validate-on-blur="!form.isFieldDirty"
						label="Epic Games Code"
						placeholder="Code.."
						required
					/>

					<Button type="submit">Submit</Button>
				</form>
			</DialogHeader>
		</DialogContent>
	</Dialog>
</template>