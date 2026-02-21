using System.Collections.Specialized;
using System.Web;
using Common.Http;

namespace API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

public class GetOwnedGamesInput
{
	public required string SteamId { get; init; }
	public bool IncludeAppInfo { get; init; } = false;
	public bool IncludePlayedFreeGames { get; init; } = true;
	public string Format { get; init; } = ResponseFormat.Json;
	public int[] AppIdsFilter { get; init; } = [];
	
	public NameValueCollection ToQueryParams() {
		var query = HttpUtility.ParseQueryString(string.Empty);
		
		query["steamid"] = SteamId;
		query["include_appinfo"] = IncludeAppInfo.ToString();
		query["include_played_free_games"] = IncludePlayedFreeGames.ToString();
		query["format"] = Format;
		
		if( AppIdsFilter.Length > 0)
			query["appids_filter"] = string.Join(",", AppIdsFilter);
		
		return query;
		
	} 
}