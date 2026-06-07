using DbCommon.BaseContext;
using IGDB.Client.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace IGDB.Client.Database;

public class IgdbDbContext(DbContextOptions<IgdbDbContext> options) : BaseDbContext<IgdbDbContext>(options)
{
	public required DbSet<IgdbToken> IgdbTokens { get; set; }
}