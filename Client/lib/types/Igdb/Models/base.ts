// Auto-generated from IGDB proto file. Do not edit manually.

export interface BaseIgdbEntity {
	id?: number | null;
	checksum?: string | null;
	createdAt?: string | null;
}

export interface BaseIgdbImageEntity extends BaseIgdbEntity {
	alphaChannel?: boolean | null;
	animated?: boolean | null;
	game?: number | null;
	height?: number | null;
	imageId?: string | null;
	url?: string | null;
	width?: number | null;
}