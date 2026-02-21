using DbCommon.BaseContext;
using IGDB.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace IGDB.Database;

public class IgdbDbContext(DbContextOptions<IgdbDbContext> options) : BaseDbContext<IgdbDbContext>(options)
{
	public required DbSet<IgdbToken> IgdbTokens { get; set; } 
}