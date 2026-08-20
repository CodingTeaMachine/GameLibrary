using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public class EpicGameInfoResponeItem
{
	[JsonPropertyName("id")]
	public required string Id { get; init; }

	[JsonPropertyName("title")]
	public required string Title { get; init; }

	[JsonPropertyName("description")]
	public string? Description { get; init; } = string.Empty;

	[JsonPropertyName("keyImages")]
	public List<EpicGameKeyImage> KeyImages { get; init; } = [];

	[JsonPropertyName("categories")]
	public List<EpicApplicationCategory> Categories { get; init; } = [];

	[JsonPropertyName("namespace")]
	public string? Namespace { get; init; }

	[JsonPropertyName("status")]
	public EpicApplicationStatus Status { get; init; }

	[JsonPropertyName("creationDate")]
	public DateTime CreationDate { get; init; }

	[JsonPropertyName("lastModifiedDate")]
	public DateTime LastModifiedDate { get; init; }

	[JsonPropertyName("customAttributes")]
	public Dictionary<string, EpicCustomAttribute> CustomAttributes { get; init; } = new();

	[JsonPropertyName("entitlementName")]
	public string? EntitlementName { get; init; }

	[JsonPropertyName("entitlementType")]
	public EpicEntitlementType EntitlementType { get; init; }

	[JsonPropertyName("itemType")]
	public EpicItemType ItemType { get; init; }

	[JsonPropertyName("releaseInfo")]
	public List<EpicReleaseInfo> ReleaseInfo { get; init; } = [];

	[JsonPropertyName("developer")]
	public string? Developer { get; init; }

	[JsonPropertyName("developerId")]
	public string? DeveloperId { get; init; }

	[JsonPropertyName("eulaIds")]
	public List<string> EulaIds { get; init; } = [];

	[JsonPropertyName("endOfSupport")]
	public bool EndOfSupport { get; init; }

	// There is a "mainGameItemList" property, but I've never seen the type of it...

	// There is an "ageRatings" property, but I've never seen the type of it...'

	[JsonPropertyName("applicationId")]
	public string? ApplicationId { get; init; }

	[JsonPropertyName("unsearchable")]
	public bool Unsearchable { get; init; }

	public DateTimeOffset? FirstReleaseDate =>
		ReleaseInfo.Count > 0
			? new DateTimeOffset(ReleaseInfo.Min(x => x.DateAdded), TimeSpan.Zero)
			: null;
}