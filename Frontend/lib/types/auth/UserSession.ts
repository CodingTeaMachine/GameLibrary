import type { ConnectedLibraryProvider } from "~/lib/types/pages/library/ConnectedLibraryProvider";

export type UserSession = {
	UserId: string
	FirstName: string | null
	LastName: string | null
	UserName: string
	Email: string
	Avatar: string | null
	ConnectedLibraryProviders: ConnectedLibraryProvider[]
}

