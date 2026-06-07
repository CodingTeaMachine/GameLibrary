using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class AgeRatingOrganizationConst
{
	public static readonly AgeRatingOrganization Esrb = new()
	{
		Id = 1,
		Name = "ESRB"
	};

	public static readonly AgeRatingOrganization Pegi = new()
	{
		Id = 2,
		Name = "PEGI"
	};

	public static readonly AgeRatingOrganization Cero = new()
	{
		Id = 3,
		Name = "CERO"
	};

	public static readonly AgeRatingOrganization Usk = new()
	{
		Id = 4,
		Name = "USK"
	};

	public static readonly AgeRatingOrganization Grac = new()
	{
		Id = 5,
		Name = "GRAC"
	};

	public static readonly AgeRatingOrganization ClassInd = new()
	{
		Id = 6,
		Name = "CLASS_IND"
	};

	public static readonly AgeRatingOrganization Acb = new()
	{
		Id = 7,
		Name = "ACB"
	};


	public static readonly IReadOnlyCollection<AgeRatingOrganization> All =
	[
		Esrb,
		Pegi,
		Cero,
		Usk,
		Grac,
		ClassInd,
		Acb
	];
}