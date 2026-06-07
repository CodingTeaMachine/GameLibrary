using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class AgeRatingCategoryConst
{
	// ESRB (organization: 1)
	public static readonly AgeRatingCategory EsrbRp = new()
	{
		Id = 1,
		Rating = "RP",
		Organization = AgeRatingOrganizationConst.Esrb
	};

	public static readonly AgeRatingCategory EsrbEc = new()
	{
		Id = 2,
		Rating = "EC",
		Organization = AgeRatingOrganizationConst.Esrb
	};

	public static readonly AgeRatingCategory EsrbE = new()
	{
		Id = 3,
		Rating = "E",
		Organization = AgeRatingOrganizationConst.Esrb
	};

	public static readonly AgeRatingCategory EsrbE10 = new()
	{
		Id = 4,
		Rating = "E10+",
		Organization = AgeRatingOrganizationConst.Esrb
	};

	public static readonly AgeRatingCategory EsrbT = new()
	{
		Id = 5,
		Rating = "T",
		Organization = AgeRatingOrganizationConst.Esrb
	};

	public static readonly AgeRatingCategory EsrbM = new()
	{
		Id = 6,
		Rating = "M",
		Organization = AgeRatingOrganizationConst.Esrb
	};

	public static readonly AgeRatingCategory EsrbAo = new()
	{
		Id = 7,
		Rating = "AO",
		Organization = AgeRatingOrganizationConst.Esrb
	};

	// PEGI (organization: 2)
	public static readonly AgeRatingCategory Pegi3 = new()
	{
		Id = 8,
		Rating = "3",
		Organization = AgeRatingOrganizationConst.Pegi
	};

	public static readonly AgeRatingCategory Pegi7 = new()
	{
		Id = 9,
		Rating = "7",
		Organization = AgeRatingOrganizationConst.Pegi
	};

	public static readonly AgeRatingCategory Pegi12 = new()
	{
		Id = 10,
		Rating = "12",
		Organization = AgeRatingOrganizationConst.Pegi
	};

	public static readonly AgeRatingCategory Pegi16 = new()
	{
		Id = 11,
		Rating = "16",
		Organization = AgeRatingOrganizationConst.Pegi
	};

	public static readonly AgeRatingCategory Pegi18 = new()
	{
		Id = 12,
		Rating = "18",
		Organization = AgeRatingOrganizationConst.Pegi
	};

	// CERO (organization: 3)
	public static readonly AgeRatingCategory CeroA = new()
	{
		Id = 13,
		Rating = "A",
		Organization = AgeRatingOrganizationConst.Cero
	};

	public static readonly AgeRatingCategory CeroB = new()
	{
		Id = 14,
		Rating = "B",
		Organization = AgeRatingOrganizationConst.Cero
	};

	public static readonly AgeRatingCategory CeroC = new()
	{
		Id = 15,
		Rating = "C",
		Organization = AgeRatingOrganizationConst.Cero
	};

	public static readonly AgeRatingCategory CeroD = new()
	{
		Id = 16,
		Rating = "D",
		Organization = AgeRatingOrganizationConst.Cero
	};

	public static readonly AgeRatingCategory CeroZ = new()
	{
		Id = 17,
		Rating = "Z",
		Organization = AgeRatingOrganizationConst.Cero
	};

	// USK (organization: 4)
	public static readonly AgeRatingCategory Usk0 = new()
	{
		Id = 18,
		Rating = "0",
		Organization = AgeRatingOrganizationConst.Usk
	};

	public static readonly AgeRatingCategory Usk6 = new()
	{
		Id = 19,
		Rating = "6",
		Organization = AgeRatingOrganizationConst.Usk
	};

	public static readonly AgeRatingCategory Usk12 = new()
	{
		Id = 20,
		Rating = "12",
		Organization = AgeRatingOrganizationConst.Usk
	};

	public static readonly AgeRatingCategory Usk16 = new()
	{
		Id = 21,
		Rating = "16",
		Organization = AgeRatingOrganizationConst.Usk
	};

	public static readonly AgeRatingCategory Usk18 = new()
	{
		Id = 22,
		Rating = "18",
		Organization = AgeRatingOrganizationConst.Usk
	};

	// GRAC (organization: 5)
	public static readonly AgeRatingCategory GracAll = new()
	{
		Id = 23,
		Rating = "ALL",
		Organization = AgeRatingOrganizationConst.Grac
	};

	public static readonly AgeRatingCategory Grac12 = new()
	{
		Id = 24,
		Rating = "12+",
		Organization = AgeRatingOrganizationConst.Grac
	};

	public static readonly AgeRatingCategory Grac15 = new()
	{
		Id = 25,
		Rating = "15+",
		Organization = AgeRatingOrganizationConst.Grac
	};

	public static readonly AgeRatingCategory Grac19 = new()
	{
		Id = 26,
		Rating = "19+",
		Organization = AgeRatingOrganizationConst.Grac
	};

	public static readonly AgeRatingCategory GracTesting = new()
	{
		Id = 27,
		Rating = "TESTING",
		Organization = AgeRatingOrganizationConst.Grac
	};

	public static readonly AgeRatingCategory Grac18 = new()
	{
		Id = 40,
		Rating = "18+",
		Organization = AgeRatingOrganizationConst.Grac
	};

	// CLASS_IND (organization: 6)
	public static readonly AgeRatingCategory ClassIndL = new()
	{
		Id = 28,
		Rating = "L",
		Organization = AgeRatingOrganizationConst.ClassInd
	};

	public static readonly AgeRatingCategory ClassInd10 = new()
	{
		Id = 29,
		Rating = "10",
		Organization = AgeRatingOrganizationConst.ClassInd
	};

	public static readonly AgeRatingCategory ClassInd12 = new()
	{
		Id = 30,
		Rating = "12",
		Organization = AgeRatingOrganizationConst.ClassInd
	};

	public static readonly AgeRatingCategory ClassInd14 = new()
	{
		Id = 31,
		Rating = "14",
		Organization = AgeRatingOrganizationConst.ClassInd
	};

	public static readonly AgeRatingCategory ClassInd16 = new()
	{
		Id = 32,
		Rating = "16",
		Organization = AgeRatingOrganizationConst.ClassInd
	};

	public static readonly AgeRatingCategory ClassInd18 = new()
	{
		Id = 33,
		Rating = "18",
		Organization = AgeRatingOrganizationConst.ClassInd
	};

	// ACB (organization: 7)
	public static readonly AgeRatingCategory AcbG = new()
	{
		Id = 34,
		Rating = "G",
		Organization = AgeRatingOrganizationConst.Acb
	};

	public static readonly AgeRatingCategory AcbPg = new()
	{
		Id = 35,
		Rating = "PG",
		Organization = AgeRatingOrganizationConst.Acb
	};

	public static readonly AgeRatingCategory AcbM = new()
	{
		Id = 36,
		Rating = "M",
		Organization = AgeRatingOrganizationConst.Acb
	};

	public static readonly AgeRatingCategory AcbMa15 = new()
	{
		Id = 37,
		Rating = "MA 15+",
		Organization = AgeRatingOrganizationConst.Acb
	};

	public static readonly AgeRatingCategory AcbR18 = new()
	{
		Id = 38,
		Rating = "R 18+",
		Organization = AgeRatingOrganizationConst.Acb
	};

	public static readonly AgeRatingCategory AcbRc = new()
	{
		Id = 39,
		Rating = "RC",
		Organization = AgeRatingOrganizationConst.Acb
	};

	public static readonly IReadOnlyCollection<AgeRatingCategory> All =
	[
		EsrbRp, EsrbEc, EsrbE, EsrbE10, EsrbT, EsrbM, EsrbAo,
		Pegi3, Pegi7, Pegi12, Pegi16, Pegi18,
		CeroA, CeroB, CeroC, CeroD, CeroZ,
		Usk0, Usk6, Usk12, Usk16, Usk18,
		GracAll, Grac12, Grac15, Grac19, GracTesting, Grac18,
		ClassIndL, ClassInd10, ClassInd12, ClassInd14, ClassInd16, ClassInd18,
		AcbG, AcbPg, AcbM, AcbMa15, AcbR18, AcbRc
	];
}