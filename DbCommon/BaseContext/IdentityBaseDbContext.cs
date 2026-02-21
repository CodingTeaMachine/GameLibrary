using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DbCommon.BaseContext;

public abstract class IdentityBaseDbContext<TContext, TUser>(DbContextOptions<TContext> options)
	: IdentityDbContext<TUser>(options) 
	where TContext : DbContext
	where TUser : IdentityUser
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