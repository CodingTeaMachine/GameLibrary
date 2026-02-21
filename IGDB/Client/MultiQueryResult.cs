using System.Text.Json.Serialization;

namespace IGDB.Client;

public class MultiQueryResult<T>
{
	[JsonPropertyName("name")]
	public required string Name { get; set; }

	[JsonPropertyName("result")]
	public List<T> Results { get; set; } = [];
}