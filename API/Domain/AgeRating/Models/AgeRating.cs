using System.ComponentModel.DataAnnotations.Schema;
using DbCommon.BaseModels;
using IGDB.Client.Models.ConstantTables;
using IGDB.Client.Models.IgdbEntities;

namespace API.Domain.AgeRating.Models;

public class AgeRating : BaseEntity, IIGdbRelatedRecord
{
	public long? IgdbId { get; set; }

	[Column(TypeName = "text")]
	public string? Synopsis { get; set; }

	public long? AgeRatingOrganizationId { get; set; }

	[NotMapped]
	public AgeRatingOrganization? Organization => AgeRatingOrganizationId is not null
		? AgeRatingOrganizationConst.All.First(a => a.Id == AgeRatingOrganizationId)
		: null;

	public long? AgeRatingCategoryId { get; set; }

	[NotMapped]
	public AgeRatingCategory? Category => AgeRatingCategoryId is not null
		? AgeRatingCategoryConst.All.First(a => a.Id == AgeRatingCategoryId)
		: null;

	public ICollection<long> DescriptionIds { get; set; } = [];

	[NotMapped]
	public ICollection<AgeRatingContentDescriptionV2> Descriptions =>
		AgeRatingContentDescriptionV2Const.All.Where(arcd => DescriptionIds.Contains(arcd.Id)).ToList();

	public long GameId { get; set; }
	public Game.Models.Game Game { get; set; } = null!;
}