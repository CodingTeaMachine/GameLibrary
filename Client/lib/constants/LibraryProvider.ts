export enum LibraryProvider {
	all = 0,
	steam = 1,
}

export type LibraryProviderId = keyof typeof LibraryProvider;