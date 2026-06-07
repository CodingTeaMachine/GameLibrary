namespace IGDB.Moc.Data;

public record MocAuthOptions
{
	public string AccessToken { get; init; } = "MOC_IGDB_TOKEN";
	public int ExpiresIn { get; init; } = 9999999;
	public bool SimulateExpired { get; init; } = false;
}