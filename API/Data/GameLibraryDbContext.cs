using API.Data.BaseDbEntities;
using API.Data.Seeders;
using API.Domain.Library.Models.Game.Models;
using API.Domain.LibraryProvider.Models;
using API.Domain.LibraryProviderConnection.Models;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.Detail.Models;
using API.Domain.User.Session;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class GameLibraryDbContext(DbContextOptions<GameLibraryDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<UserDetail> UserDetails { get; set; }
    public DbSet<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; }
    public DbSet<LibraryProvider> LibraryProviders { get; set; }
    public DbSet<LibraryProviderConnection> LibraryProviderLogins { get; set; }
    public DbSet<Game> Games { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // UserDetail - ApplicationUser
        builder.Entity<UserDetail>()
            .HasOne(ud => ud.User)
            .WithOne(u => u.UserDetail)
            .HasForeignKey<UserDetail>(ud => ud.UserId);

        // ApplicationUser - UserDetail
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.UserDetail)
            .WithOne(u => u.User)
            .HasForeignKey<ApplicationUser>(u => u.UserDetailId);

        // InvalidatedRefreshToken -> ApplicationUser
        builder.Entity<InvalidatedRefreshToken>()
            .HasOne(irt => irt.User)
            .WithMany(u => u.InvalidatedRefreshTokens)
            .HasForeignKey(irt => irt.UserId);


        // LibraryProviderConnection -> ApplicationUser
        builder.Entity<LibraryProviderConnection>()
            .HasOne(lpl => lpl.User)
            .WithMany(u => u.LibraryProviderConnections)
            .HasForeignKey(lpl => lpl.UserId);

        // LibraryProviderConnection -> LibraryProvider
        builder.Entity<LibraryProviderConnection>()
            .HasOne(lpl => lpl.LibraryProvider)
            .WithMany(lp => lp.LibraryProviderConnections)
            .HasForeignKey(lpl => lpl.LibraryProviderId);

        builder.Entity<LibraryProvider>()
            .Property(lb => lb.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        builder.Entity<LibraryProvider>()
            .Property(lb => lb.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        // LibraryProvider data
        builder.Entity<LibraryProvider>()
            .HasData(LibraryProviderSeeder.LibraryProviderSeed);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        AddTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void AddTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && e.State is EntityState.Added or EntityState.Modified);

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
}