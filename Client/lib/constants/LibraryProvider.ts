export enum LibraryProvider {
	All = 0,
	Steam = 1,
}

export type LibraryProviderName = Lowercase<keyof typeof LibraryProvider>;