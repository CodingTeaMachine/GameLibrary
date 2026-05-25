export enum SyncStatus {
	Idle = -1,
	Running = 0,
	Done = 1,
	Failed = 2,
}

export type SyncUpdate = {
	Status: SyncStatus,
	TotalProgress: number,
	StorefrontProgress: number,
	StorefrontId: number,
	Message: string | null
}