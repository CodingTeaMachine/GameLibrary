import { z } from "zod";

export const StorefrontConnectSchema = z.object({
	code: z.string(),
});
