using System.Text.Json.Serialization;

namespace IGDB.Models;

public abstract class BaseIgdbEntity 
{
	[JsonPropertyName("id")]
	public ulong Id { get; set; }
	
	[JsonPropertyName("checksum")]
	public string? Checksum { get; set; }
	
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; set; }
}