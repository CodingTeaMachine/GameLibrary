using System.Linq.Expressions;
using API.Data.Seeders;
using API.Domain.Game.Models;
using API.Domain.Game.Subdomain.GameScreenshot.Models;
using API.Domain.Game.Subdomain.LanguageSupport.Models;
using API.Domain.Storefront.Models;
using API.Domain.StorefrontConnection.Models;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.Detail.Models;
using API.Domain.User.OwnedGames.Models;
using API.Domain.User.Session;
using DbCommon.BaseContext;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class GameLibraryDbContext(DbContextOptions<GameLibraryDbContext> options)
    : IdentityBaseDbContext<GameLibraryDbContext, ApplicationUser>(options)
{
    public DbSet<UserDetail> UserDetails { get; set; }
    public DbSet<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; }
    public DbSet<Storefront> Storefronts { get; set; }
    public DbSet<StorefrontConnection> StorefrontLogins { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<UserOwnedGameOnStorefront> UserOwnedGamesOnStorefronts { get; set; }
    public DbSet<LanguageSupport> LanguageSupports { get; set; }
    public DbSet<GameScreenshot> GameScreenshots { get; set; }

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
        
        // StorefrontConnection -> ApplicationUser
        builder.Entity<StorefrontConnection>()
            .HasOne(storefrontConnection => storefrontConnection.User)
            .WithMany(u => u.StorefrontConnections)
            .HasForeignKey(storefrontConnection => storefrontConnection.UserId);

        // StorefrontConnection -> Storefront
        builder.Entity<StorefrontConnection>()
            .HasOne(storefrontConnection => storefrontConnection.Storefront)
            .WithMany(storefront => storefront.StorefrontConnections)
            .HasForeignKey(storefrontConnection => storefrontConnection.StorefrontId);

        builder.Entity<Storefront>()
            .Property(storefront => storefront.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        builder.Entity<Storefront>()
            .Property(storefront => storefront.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        // Storefront data
        builder.Entity<Storefront>()
            .HasData(StorefrontSeeder.StorefrontSeed);
        
        // User -> Game -> Storefront
        builder.Entity<UserOwnedGameOnStorefront>()
            .HasIndex(x => new { x.UserId, x.GameId, x.StorefrontId })
            .IsUnique();
        
        builder.Entity<UserOwnedGameOnStorefront>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId);

        builder.Entity<UserOwnedGameOnStorefront>()
            .HasOne(x => x.Game)
            .WithMany()
            .HasForeignKey(x => x.GameId);

        builder.Entity<UserOwnedGameOnStorefront>()
            .HasOne(x => x.Storefront)
            .WithMany()
            .HasForeignKey(x => x.StorefrontId);

        builder.Entity<LanguageSupport>(e =>
        {
            e.HasKey(ls => ls.Id);
            
            e.HasOne(ls => ls.Game)
                .WithMany(g => g.LanguageSupports)
                .HasForeignKey(ls => ls.GameId);

            e.Ignore(ls => ls.Language);
            e.Ignore(ls => ls.LanguageSupportType);
        });

        builder.Entity<GameScreenshot>()
            .HasOne(screenshot => screenshot.Game)
            .WithMany(g => g.Screenshots)
            .HasForeignKey(screenshot => screenshot.GameId);

        builder.Entity<Game>(e =>
        {
            e.Ignore(g => g.Genres);
            e.Ignore(g => g.Themes);
        });
    }
}