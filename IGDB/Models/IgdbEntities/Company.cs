// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using System.Collections.Generic;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("companies")]
public sealed class Company : BaseIgdbEntity
{
    [JsonPropertyName("change_date")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? ChangeDate { get; set; }

    [JsonPropertyName("changed_company_id")]
    public Company? ChangedCompanyId { get; set; }

    [JsonPropertyName("country")]
    public int? Country { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("developed")]
    public List<Game>? Developed { get; set; }

    [JsonPropertyName("logo")]
    public CompanyLogo? Logo { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("parent")]
    public Company? Parent { get; set; }

    [JsonPropertyName("published")]
    public List<Game>? Published { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    [JsonPropertyName("start_date")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? StartDate { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("websites")]
    public List<CompanyWebsite>? Websites { get; set; }

    [JsonPropertyName("status")]
    public CompanyStatus? Status { get; set; }

    [JsonPropertyName("start_date_format")]
    public DateFormat? StartDateFormat { get; set; }

    [JsonPropertyName("change_date_format")]
    public DateFormat? ChangeDateFormat { get; set; }

    [JsonPropertyName("company_size")]
    public CompanySize? CompanySize { get; set; }

    [JsonPropertyName("company_type_histories")]
    public List<CompanyTypeHistory>? CompanyTypeHistories { get; set; }
}