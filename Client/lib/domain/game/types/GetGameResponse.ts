export type GetGameResponse = {
	Game: GetGameResponseGame,
	OwnedOnStorefronts: number[],
}

export type GetGameResponseGame = {
	Id: number,
	Name: string,
	CoverUrl: string | null,
	Summary: string | null,
	AvailableStorefrontIds: number[]
}