export type GetGameResponse = { Game: GetGameResponseGame }

export type GetGameResponseGame = {
	Id: number,
	Name: string,
	CoverUrl: string,
}