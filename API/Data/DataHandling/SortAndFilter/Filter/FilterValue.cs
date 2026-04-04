using System.Text.Json.Serialization;

namespace API.Data.DataHandling.SortAndFilter.Filter;

[JsonConverter(typeof(FilterValueConverter))]
public record FilterValue(string[] Values)
{
	public bool IsArray => Values.Length > 1;
	public string Single => Values[0];
};