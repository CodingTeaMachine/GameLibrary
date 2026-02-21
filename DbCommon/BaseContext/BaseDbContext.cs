using Microsoft.EntityFrameworkCore;

namespace DbCommon.BaseContext;

public abstract class BaseDbContext<TDbContext>(DbContextOptions<TDbContext> options) 
	: DbContext(options)
	where TDbContext : DbContext
{
	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		DbContextHelper.ApplySoftDeletesFilter(builder);
	}
	
	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
	{
		DbContextHelper.AddTimestamps(ChangeTracker);
		DbContextHelper.HandleSoftDeletes(ChangeTracker);
		return base.SaveChangesAsync(cancellationToken);
	}

	public override int SaveChanges()
	{
		DbContextHelper.AddTimestamps(ChangeTracker);
		DbContextHelper.HandleSoftDeletes(ChangeTracker);
		return base.SaveChanges();
	}
}