using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
[SuppressMessage("ReSharper", "InconsistentNaming")]
public enum EpicEntitlementType
{
	ENTITLEMENT,
	AUDIENCE,
	EXECUTABLE,
	INGAMEITEM
}