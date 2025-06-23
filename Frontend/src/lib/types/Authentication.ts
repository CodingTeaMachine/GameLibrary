import type { LibraryProvider } from "./LibraryProvider"

export type LoggedInUser = {
    UserId: string,
    FirstName: string|null,
    LastName: string|null,
    UserName: string,
    Email: string,
    Avatar?: string,
    ConnectedLibraryProviders: LibraryProvider[]
}
