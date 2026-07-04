<script setup lang="ts">
import { Plus, RefreshCw } from "lucide-vue-next";
import { toast } from "vue-sonner";

import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuTrigger
} from "~/components/shadcn/ui/dropdown-menu";
import { Button } from "~/components/shadcn/ui/button";
import { Tooltip, TooltipContent, TooltipProvider, TooltipTrigger } from "~/components/shadcn/ui/tooltip";
import { Spinner } from "~/components/shadcn/ui/spinner";
import { Toaster } from "~/components/shadcn/ui/sonner";

import StorefrontIcon from "~/components/custom/misc/StorefrontIcon.vue";

import { useGenericErrorHandler } from "~/lib/form/UseGenericErrorHandler";
import { Storefront as StorefrontEnum } from "~/lib/constants/Storefront";
import { SyncStatus } from "~/lib/types/sync/Sync";

import { useSyncProgress } from "~/composables/useSyncProgress";
import ConnectStorefronts from "~/components/pages/library/ConnectStorefronts.vue";

const userStore = useUserStore();

const { $i18n, $api } = useNuxtApp();

type Emits = {
	(e: 'reloadList'): void
}

const emit = defineEmits<Emits>();

function onFinish(status: SyncStatus.Done | SyncStatus.Failed) {
	if (status === SyncStatus.Failed) {
		toast.error($i18n.t("validation.error"), { description: $i18n.t("pages.library.sync_status.failed") });
	} else {
		toast.success($i18n.t("validation.success"), { description: $i18n.t("pages.library.sync_status.success") });
		emit("reloadList");
	}
}

const jobId = ref<string | null>(null);
const { totalProgress, storefrontProgress, storefrontId, error } = useSyncProgress(jobId, onFinish);

async function syncGames(storefrontId: number) {
	try {
		const response = await $api<{ jobId: string }>(`/api/library/sync`, {
			method: "POST",
			body: { StorefrontId: storefrontId }
		});

		jobId.value = response.jobId;

		toast.info($i18n.t("pages.library.sync_status.started"));
	} catch (error) {
		useGenericErrorHandler()
			.handleError(error);
	}
}

async function cancel() {
	if (!jobId.value) return;
	await $api(`/api/library/sync/${ jobId.value }`, { method: "DELETE" });
	jobId.value = null;
}

watch(error, _ =>
	toast.error($i18n.t("validation.error"), { description: $i18n.t("pages.library.sync_status.failed") })
);

const userConnectedStorefronts = computed(() => userStore.userSession!.ConnectedStorefronts);
</script>

<template>

	<Toaster/>


	<div class="flex items-center gap-2">
		<TooltipProvider v-if="storefrontId">
			<Tooltip>
				<TooltipTrigger as-child>
					<Button>
						<Spinner/>
						<StorefrontIcon :StorefrontId="storefrontId"/>
					</Button>
				</TooltipTrigger>
				<TooltipContent side="bottom">
					<ul>
						<li>Total progress: {{ totalProgress }}</li>
						<li>Storefront progress: {{ storefrontProgress }}</li>
					</ul>
				</TooltipContent>
			</Tooltip>
		</TooltipProvider>

		<ConnectStorefronts>
			<Button>
				<Plus color="black"/>
			</Button>
		</ConnectStorefronts>


		<DropdownMenu>
			<DropdownMenuTrigger as-child>
				<Button class="w-fit">
					<RefreshCw/>
					{{ $i18n.t("pages.library.sync_games") }}
				</Button>
			</DropdownMenuTrigger>
			<DropdownMenuContent>

				<DropdownMenuItem @click="() => syncGames(StorefrontEnum.All)">
					<RefreshCw/>
					{{ $i18n.t("library_providers.all") }}
				</DropdownMenuItem>

				<DropdownMenuItem v-for="connectedStorefront in userConnectedStorefronts"
				                  @click="syncGames(connectedStorefront.Id)">

					<StorefrontIcon :StorefrontId="connectedStorefront.Id"/>

					{{ connectedStorefront.Name }}
				</DropdownMenuItem>
			</DropdownMenuContent>
		</DropdownMenu>
	</div>
</template>

<style scoped>

</style>