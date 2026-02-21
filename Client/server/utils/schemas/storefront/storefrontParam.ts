import {z} from 'zod'

import { storefrontNameSchema } from "~/lib/constants/Storefront";

export const StorefrontParamSchema = z.object({
	storefront: storefrontNameSchema,
})
