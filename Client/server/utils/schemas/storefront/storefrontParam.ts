import {z} from 'zod'

import { storefrontIdSchema } from "~/lib/constants/Storefront";

export const StorefrontParamSchema = z.object({
	StorefrontId: storefrontIdSchema,
})
