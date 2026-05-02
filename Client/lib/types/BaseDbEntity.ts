export type BaseDbEntity = {
	Id: number;
	CreatedAt: string;
	UpdatedAt: string;
	DeletedAt: string | null;
	IsDeleted: boolean;
}