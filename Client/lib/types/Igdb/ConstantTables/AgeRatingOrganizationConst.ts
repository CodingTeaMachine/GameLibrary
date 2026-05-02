import type { AgeRatingOrganization } from "~/lib/types/Igdb/Models";

export const AgeRatingOrganizationConst = {
	Esrb: {
		id: 1,
		name: "ESRB",
	},

	Pegi: {
		id: 2,
		name: "PEGI",
	},

	Cero: {
		id: 3,
		name: "CERO",
	},

	Usk: {
		id: 4,
		name: "USK",
	},

	Grac: {
		id: 5,
		name: "GRAC",
	},

	ClassInd: {
		id: 6,
		name: "CLASS_IND",
	},

	Acb: {
		id: 7,
		name: "ACB",
	},

} as const satisfies Record<string, AgeRatingOrganization>;

export const AllAgeRatingOrganizations: readonly AgeRatingOrganization[] = Object.values(AgeRatingOrganizationConst);
