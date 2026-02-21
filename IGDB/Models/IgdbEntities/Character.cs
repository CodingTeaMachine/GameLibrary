// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using System.Collections.Generic;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("characters")]
public sealed class Character : BaseIgdbEntity
{
    [JsonPropertyName("akas")]
    public List<string>? Akas { get; set; }

    [JsonPropertyName("country_name")]
    public string? CountryName { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("games")]
    public List<Game>? Games { get; set; }

    [JsonPropertyName("mug_shot")]
    public CharacterMugShot? MugShot { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("character_gender")]
    public CharacterGender? CharacterGender { get; set; }

    [JsonPropertyName("character_species")]
    public CharacterSpecie? CharacterSpecies { get; set; }
}