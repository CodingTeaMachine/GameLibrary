import type { ConnectedLibraryProvider } from "~/lib/domain/libraryProvider/types/ConnectedLibraryProvider";

export type UserSession = {
	UserId: string
	FirstName: string | null
	LastName: string | null
	UserName: string
	Email: string
	Avatar: string | null
	ConnectedLibraryProviders: ConnectedLibraryProvider[]
}

