import { Storefront as StorefrontEnum } from "../constants/Storefront";

export type Storefront = {
	Id: string,
	Name: string,
}

export type SidebarStorefrontMeta = {
	StorefrontId: StorefrontEnum
}
