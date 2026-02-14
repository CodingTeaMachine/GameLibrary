using API.Data.Seeders;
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

        // LibraryProvider data
        builder.Entity<LibraryProvider>()
            .HasData(LibraryProviderSeeder.LibraryProviderSeed);

        // LibraryProviderConnection IsDeleted default value
        builder.Entity<LibraryProviderConnection>()
            .Property(lpl => lpl.IsDeleted)
            .HasDefaultValue(false);
        
        // LibraryProviderConnection CreatedAt default value
        builder.Entity<LibraryProviderConnection>()
            .Property(lpl => lpl.CreatedAt)
            .HasDefaultValue(DateTime.UtcNow);

    }
}