using DbCommon.BaseModels;

namespace IGDB.Models.Auth;

public class IgdbToken : BaseEntity
{
	public required string Token { get; set; }
	public required string TokenType { get; set; }
	public DateTime ExpiresAt { get; set; }
}