import type { Storefront } from "~/lib/domain/storefront/types/Storefront";

export type UserSession = {
	UserId: string
	FirstName: string | null
	LastName: string | null
	UserName: string
	Email: string
	Avatar: string | null
	ConnectedStorefronts: Storefront[]
}

