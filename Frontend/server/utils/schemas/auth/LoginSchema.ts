import { z } from "zod/v4";

export default z.object({
	email: z.email(),
	password: z.string(),
});