<script setup lang="ts">

import { Card, CardContent, CardHeader, CardTitle } from "~/components/shadcn/ui/card";
import { Button } from "~/components/shadcn/ui/button";
import { libraryProviders } from "~/lib/constants/pages/Library/LibraryProviders";
import { LibraryProvider } from "~/lib/constants/LibraryProvider";
import { useSteam } from "~/composables/useSteam";

const { $i18n } = useNuxtApp();

const connectLibraryProvider = (libraryProvider: LibraryProvider) => {
	if (libraryProvider === LibraryProvider.Steam) {
		useSteam().linkSteamAccount();
	}
};

</script>

<template>
	<ClientOnly>
		<div class="flex min-h-full flex-col items-center justify-center">
			<Card>
				<CardHeader class="text-center">
					<CardTitle class="text-xl"> {{ $i18n.t("pages.library.no-libraries-connected") }}</CardTitle>
				</CardHeader>
				<CardContent>
					<div class="flex flex-col gap-2">
						<div class="text-center mb-4"> {{ $i18n.t("pages.library.connect-your-library") }}</div>

						<template v-for="libraryProvider in libraryProviders" :key="libraryProvider.title">
							<Button class="w-2/3 mx-auto"
									@click="() => connectLibraryProvider(libraryProvider.meta!.LibraryProviderId)">
								<Icon v-if="typeof libraryProvider.icon === 'string'" :name="libraryProvider.icon"/>
								<component v-else :is="libraryProvider.icon"/>
								{{ $i18n.t(libraryProvider.title) }}
							</Button>
						</template>

					</div>
				</CardContent>
			</Card>
		</div>
	</ClientOnly>

</template>