using System.Linq.Expressions;
using DbCommon.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DbCommon.BaseContext;

public static class DbContextHelper
{
	public static void ApplySoftDeleteFilters(ModelBuilder builder)
	{
		foreach (var entityType in builder.Model.GetEntityTypes())
		{
			if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
			{
				builder.Entity(entityType.ClrType)
					.HasQueryFilter(BuildSoftDeleteFilter(entityType.ClrType));
			}
		}
	}

	public static void AddTimestamps(ChangeTracker changeTracker)
	{
		var entries = changeTracker.Entries()
			.Where(e => e is { Entity: IDbRecord, State: EntityState.Added or EntityState.Modified });

		foreach (var entry in entries)
		{
			var entity = (BaseEntity)entry.Entity;
            
			if (entry.State == EntityState.Added) 
				entity.CreatedAt = DateTime.UtcNow;
            
			entity.UpdatedAt = DateTime.UtcNow;
			entity.IsDeleted = false;
			entity.DeletedAt = null;
		}
	}

	public static void HandleSoftDeletes(ChangeTracker changeTracker)
	{
		var softDeletedEntities = changeTracker.Entries<ISoftDelete>()
			.Where(e => e.State == EntityState.Deleted);

		foreach (var entry in softDeletedEntities)
		{
			entry.State = EntityState.Modified;
			entry.Entity.DeletedAt = DateTime.UtcNow;
			entry.Entity.IsDeleted = true;
		}
	}

	public static void ApplySoftDeletesFilter(ModelBuilder builder)
	{
		foreach (var entityType in builder.Model.GetEntityTypes())
		{
			if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
			{
				builder.Entity(entityType.ClrType)
					.HasQueryFilter(BuildSoftDeleteFilter(entityType.ClrType));
			}
		}
	}
    
	private static LambdaExpression BuildSoftDeleteFilter(Type type)
	{
		var param = Expression.Parameter(type, "e");
		var body = Expression.Equal(
			Expression.Property(param, nameof(ISoftDelete.IsDeleted)),
			Expression.Constant(false)
		);
		return Expression.Lambda(body, param);
	}
}