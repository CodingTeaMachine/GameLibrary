<script setup lang="ts">
import { Card, CardContent, CardHeader, CardTitle } from "~/components/shadcn/ui/card";
import { Button } from "~/components/shadcn/ui/button";
import { Storefront, StorefrontIcons, useSupportedStorefronts } from "~/lib/constants/Storefront";
import { useSteam } from "~/composables/useSteam";

const { $i18n } = useNuxtApp();

const supportedStorefronts = useSupportedStorefronts();

const connectStorefront = (storefront: Storefront) => {
	if (storefront === Storefront.Steam) {
		useSteam().linkSteamAccount();
	}
};


</script>

<template>
	<ClientOnly>
		<div class="flex min-h-full flex-col items-center justify-center">
			<Card>
				<CardHeader class="text-center">
					<CardTitle class="text-xl"> {{ $i18n.t("pages.library.no_libraries_connected") }}</CardTitle>
				</CardHeader>
				<CardContent>
					<div class="flex flex-col gap-2">
						<div class="text-center mb-4"> {{ $i18n.t("pages.library.connect_your_library") }}</div>

						<template v-for="connectedStorefront in supportedStorefronts" :key="connectedStorefront.title">
							<Button class="w-2/3 mx-auto" @click="() => connectStorefront(connectedStorefront.Id)">
								
								<template v-if="connectedStorefront.Id in StorefrontIcons">
									<Icon v-if="typeof StorefrontIcons[connectedStorefront.Id] === 'string'" :name="StorefrontIcons[connectedStorefront.Id] as string"/>
									<component v-else :is="StorefrontIcons[connectedStorefront.Id]"/>
								</template>
								
								{{ connectedStorefront.Name }}
								
							</Button>
						</template>

					</div>
				</CardContent>
			</Card>
		</div>
	</ClientOnly>

</template>