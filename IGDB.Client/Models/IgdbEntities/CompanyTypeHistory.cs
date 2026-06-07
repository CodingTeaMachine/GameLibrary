// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("company_type_histories")]
public sealed class CompanyTypeHistory : BaseIgdbEntity
{
	[JsonPropertyName("company")]
	public Company? Company { get; set; }

	[JsonPropertyName("company_type")]
	public CompanyType? CompanyType { get; set; }

	[JsonPropertyName("parent_company")]
	public Company? ParentCompany { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}