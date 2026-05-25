import type { Ref } from "vue";
import { SyncStatus, type SyncUpdate } from "~/lib/types/sync/Sync";

export function useSyncProgress(jobId: Ref<string | null>, onFinish: (status: SyncStatus.Done | SyncStatus.Failed) => void) {
	const status = ref<SyncStatus>(SyncStatus.Idle);
	const totalProgress = ref<number>(0);
	const storefrontProgress = ref<number>(0);
	const storefrontId = ref<number | null>(null);
	const error = ref<string | null>(null);

	let es: EventSource | null = null;

	function connect() {
		if (jobId.value == null)
			return;

		es = new EventSource(`/api/library/sync/${ jobId.value }`);

		es.onopen = (e) => {
			console.log("open", { e });
		};

		es.onmessage = (e) => {
			const update = JSON.parse(e.data) as SyncUpdate;

			status.value = update.Status;
			totalProgress.value = update.TotalProgress;
			storefrontProgress.value = update.StorefrontProgress;
			storefrontId.value = update.StorefrontId;

			if (update.Message)
				error.value = update.Message;

			if (update.Status === SyncStatus.Done) {
				es?.close();

				onFinish(update.Status);
				reset();
				error.value = null;
			} else if (update.Status === SyncStatus.Failed) {
				es?.close();

				onFinish(update.Status);
				reset();
				error.value = "Connection lost"; //TODO: i18n
			}
		};

		es.onerror = (e) => {
			error.value = "Connection lost"; //TODO: i18n
			es?.close();
			onFinish(SyncStatus.Failed);
		};
	}

	function disconnect() {
		status.value = SyncStatus.Idle;
		reset();
		error.value = null;

		es?.close();
		es = null;
	}

	function reset() {
		totalProgress.value = 0;
		storefrontProgress.value = 0;
		storefrontId.value = null;
	}

	watch(jobId, (val) => {
		disconnect();

		if (val)
			connect();
	});

	onUnmounted(disconnect);


	return {
		status,
		totalProgress,
		storefrontProgress,
		storefrontId,
		error,
		disconnect,
	};
}