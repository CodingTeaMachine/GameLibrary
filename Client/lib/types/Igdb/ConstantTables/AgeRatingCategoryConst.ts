import type { AgeRatingCategory } from "~/lib/types/Igdb/Models";
import { AgeRatingOrganizationConst } from "./AgeRatingOrganizationConst";

export const AgeRatingCategoryConst = {
	EsrbRp: {
		id: 1,
		rating: "RP",
		organization: AgeRatingOrganizationConst.Esrb,
	},

	EsrbEc: {
		id: 2,
		rating: "EC",
		organization: AgeRatingOrganizationConst.Esrb,
	},

	EsrbE: {
		id: 3,
		rating: "E",
		organization: AgeRatingOrganizationConst.Esrb,
	},

	EsrbE10: {
		id: 4,
		rating: "E10+",
		organization: AgeRatingOrganizationConst.Esrb,
	},

	EsrbT: {
		id: 5,
		rating: "T",
		organization: AgeRatingOrganizationConst.Esrb,
	},

	EsrbM: {
		id: 6,
		rating: "M",
		organization: AgeRatingOrganizationConst.Esrb,
	},

	EsrbAo: {
		id: 7,
		rating: "AO",
		organization: AgeRatingOrganizationConst.Esrb,
	},

	Pegi3: {
		id: 8,
		rating: "3",
		organization: AgeRatingOrganizationConst.Pegi,
	},

	Pegi7: {
		id: 9,
		rating: "7",
		organization: AgeRatingOrganizationConst.Pegi,
	},

	Pegi12: {
		id: 10,
		rating: "12",
		organization: AgeRatingOrganizationConst.Pegi,
	},

	Pegi16: {
		id: 11,
		rating: "16",
		organization: AgeRatingOrganizationConst.Pegi,
	},

	Pegi18: {
		id: 12,
		rating: "18",
		organization: AgeRatingOrganizationConst.Pegi,
	},

	CeroA: {
		id: 13,
		rating: "A",
		organization: AgeRatingOrganizationConst.Cero,
	},

	CeroB: {
		id: 14,
		rating: "B",
		organization: AgeRatingOrganizationConst.Cero,
	},

	CeroC: {
		id: 15,
		rating: "C",
		organization: AgeRatingOrganizationConst.Cero,
	},

	CeroD: {
		id: 16,
		rating: "D",
		organization: AgeRatingOrganizationConst.Cero,
	},

	CeroZ: {
		id: 17,
		rating: "Z",
		organization: AgeRatingOrganizationConst.Cero,
	},

	Usk0: {
		id: 18,
		rating: "0",
		organization: AgeRatingOrganizationConst.Usk,
	},

	Usk6: {
		id: 19,
		rating: "6",
		organization: AgeRatingOrganizationConst.Usk,
	},

	Usk12: {
		id: 20,
		rating: "12",
		organization: AgeRatingOrganizationConst.Usk,
	},

	Usk16: {
		id: 21,
		rating: "16",
		organization: AgeRatingOrganizationConst.Usk,
	},

	Usk18: {
		id: 22,
		rating: "18",
		organization: AgeRatingOrganizationConst.Usk,
	},

	GracAll: {
		id: 23,
		rating: "ALL",
		organization: AgeRatingOrganizationConst.Grac,
	},

	Grac12: {
		id: 24,
		rating: "12+",
		organization: AgeRatingOrganizationConst.Grac,
	},

	Grac15: {
		id: 25,
		rating: "15+",
		organization: AgeRatingOrganizationConst.Grac,
	},

	Grac19: {
		id: 26,
		rating: "19+",
		organization: AgeRatingOrganizationConst.Grac,
	},

	GracTesting: {
		id: 27,
		rating: "TESTING",
		organization: AgeRatingOrganizationConst.Grac,
	},

	Grac18: {
		id: 40,
		rating: "18+",
		organization: AgeRatingOrganizationConst.Grac,
	},

	ClassIndL: {
		id: 28,
		rating: "L",
		organization: AgeRatingOrganizationConst.ClassInd,
	},

	ClassInd10: {
		id: 29,
		rating: "10",
		organization: AgeRatingOrganizationConst.ClassInd,
	},

	ClassInd12: {
		id: 30,
		rating: "12",
		organization: AgeRatingOrganizationConst.ClassInd,
	},

	ClassInd14: {
		id: 31,
		rating: "14",
		organization: AgeRatingOrganizationConst.ClassInd,
	},

	ClassInd16: {
		id: 32,
		rating: "16",
		organization: AgeRatingOrganizationConst.ClassInd,
	},

	ClassInd18: {
		id: 33,
		rating: "18",
		organization: AgeRatingOrganizationConst.ClassInd,
	},

	AcbG: {
		id: 34,
		rating: "G",
		organization: AgeRatingOrganizationConst.Acb,
	},

	AcbPg: {
		id: 35,
		rating: "PG",
		organization: AgeRatingOrganizationConst.Acb,
	},

	AcbM: {
		id: 36,
		rating: "M",
		organization: AgeRatingOrganizationConst.Acb,
	},

	AcbMa15: {
		id: 37,
		rating: "MA 15+",
		organization: AgeRatingOrganizationConst.Acb,
	},

	AcbR18: {
		id: 38,
		rating: "R 18+",
		organization: AgeRatingOrganizationConst.Acb,
	},

	AcbRc: {
		id: 39,
		rating: "RC",
		organization: AgeRatingOrganizationConst.Acb,
	},

} as const satisfies Record<string, AgeRatingCategory>;

export const AllAgeRatingCategorys: readonly AgeRatingCategory[] = Object.values(AgeRatingCategoryConst);
