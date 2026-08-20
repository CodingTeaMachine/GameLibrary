using API.Data.Seeders;
using API.Domain.AgeRating.Models;
using API.Domain.Company.Models;
using API.Domain.CompanyWebsite.Models;
using API.Domain.Franchise.Models;
using API.Domain.Game.Models;
using API.Domain.GameOnStorefront.Models;
using API.Domain.GameScreenshot.Models;
using API.Domain.GameSource.Models;
using API.Domain.GameWebsite.Models;
using API.Domain.InvolvedCompany.Models;
using API.Domain.LanguageSupport.Models;
using API.Domain.Storefront.Models;
using API.Domain.StorefrontConnection.Models;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.Detail.Models;
using API.Domain.User.OwnedGames.Models;
using API.Domain.User.Session;
using API.Domain.User.SyncLibraryEvent.Models;
using DbCommon.BaseContext;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class GameLibraryDbContext(DbContextOptions<GameLibraryDbContext> options)
	: IdentityBaseDbContext<GameLibraryDbContext, ApplicationUser>(options)
{
	public DbSet<UserDetail> UserDetails { get; set; }
	public DbSet<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; }
	public DbSet<Storefront> Storefronts { get; set; }
	public DbSet<StorefrontConnection> StorefrontConnections { get; set; }
	public DbSet<Game> Games { get; set; }
	public DbSet<GameWebsite> GameWebsites { get; set; }
	public DbSet<UserOwnedGameOnStorefront> UserOwnedGamesOnStorefronts { get; set; }
	public DbSet<LanguageSupport> LanguageSupports { get; set; }
	public DbSet<GameScreenshot> GameScreenshots { get; set; }
	public DbSet<GameOnStorefront> GameOnStorefronts { get; set; }
	public DbSet<GameSource> GameSources { get; set; }
	public DbSet<SyncLibraryEvent> SyncLibraryEvents { get; set; }

	public DbSet<Company> Companies { get; set; }
	public DbSet<CompanyWebsite> CompanyWebsites { get; set; }
	public DbSet<Franchise> Franchises { get; set; }
	public DbSet<AgeRating> AgeRatings { get; set; }
	public DbSet<InvolvedCompany> InvolvedCompanies { get; set; }


	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		// UserDetail -> ApplicationUser (dependent holds FK, configured once)
		builder.Entity<UserDetail>()
			.HasOne(ud => ud.User)
			.WithOne(u => u.UserDetail)
			.HasForeignKey<UserDetail>(ud => ud.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		// InvalidatedRefreshToken -> ApplicationUser
		builder.Entity<InvalidatedRefreshToken>()
			.HasOne(irt => irt.User)
			.WithMany(u => u.InvalidatedRefreshTokens)
			.HasForeignKey(irt => irt.UserId);

		// StorefrontConnection -> ApplicationUser + Storefront
		builder.Entity<StorefrontConnection>(e =>
		{
			e.HasOne(sc => sc.User)
				.WithMany(u => u.StorefrontConnections)
				.HasForeignKey(sc => sc.UserId);

			e.HasOne(sc => sc.Storefront)
				.WithMany(s => s.StorefrontConnections)
				.HasForeignKey(sc => sc.StorefrontId);
		});

		// Storefront seed data
		builder.Entity<Storefront>()
			.HasData(StorefrontSeeder.StorefrontSeed);

		// UserOwnedGameOnStorefront -> User, Game, Storefront
		builder.Entity<UserOwnedGameOnStorefront>(e =>
		{
			e.HasIndex(x => new { x.UserId, x.GameId, x.StorefrontId }).IsUnique();

			e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
			e.HasOne(x => x.Game).WithMany().HasForeignKey(x => x.GameId);
			e.HasOne(x => x.Storefront).WithMany().HasForeignKey(x => x.StorefrontId);
		});

		// LanguageSupport -> Game
		builder.Entity<LanguageSupport>(e =>
		{
			e.HasOne(ls => ls.Game)
				.WithMany(g => g.LanguageSupports)
				.HasForeignKey(ls => ls.GameId);

			e.Ignore(ls => ls.Language);
			e.Ignore(ls => ls.LanguageSupportType);
		});

		// GameScreenshot -> Game
		builder.Entity<GameScreenshot>()
			.HasOne(gs => gs.Game)
			.WithMany(g => g.Screenshots)
			.HasForeignKey(gs => gs.GameId);

		// GameOnStorefront -> Game + Storefront
		builder.Entity<GameOnStorefront>(e =>
		{
			e.HasOne(go => go.Game)
				.WithMany(g => g.GameOnStorefronts)
				.HasForeignKey(go => go.GameId);

			e.HasOne(go => go.Storefront)
				.WithMany(s => s.GameOnStorefronts)
				.HasForeignKey(go => go.StorefrontId);

			e.HasIndex(go => new { OutsideGameId = go.StorefrontGameId, go.GameId, go.StorefrontId }).IsUnique();
		});

		// GameSource -> Game (1-1, cascade) + Storefront
		builder.Entity<GameSource>(e =>
		{
			e.HasOne(gs => gs.Game)
				.WithOne(g => g.GameSource)
				.HasForeignKey<GameSource>(gs => gs.GameId)
				.OnDelete(DeleteBehavior.Cascade);

			e.HasOne(gs => gs.Storefront)
				.WithMany(s => s.GamesFromStorefront)
				.HasForeignKey(gs => gs.StorefrontId);
		});

		// SyncLibraryEvent -> ApplicationUser + Storefront
		builder.Entity<SyncLibraryEvent>(e =>
		{
			e.HasOne(sle => sle.User)
				.WithMany(u => u.SyncLibraryEvents)
				.HasForeignKey(sle => sle.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			e.HasOne(sle => sle.Storefront)
				.WithMany(s => s.SyncLibraryEvents)
				.HasForeignKey(sle => sle.StorefrontId);
		});

		// Company <-> Game
		builder.Entity<InvolvedCompany>(e =>
		{
			e.HasOne(ic => ic.Company)
				.WithMany(c => c.InvolvedCompanies)
				.OnDelete(DeleteBehavior.Cascade);

			e.HasOne(ic => ic.Game)
				.WithMany(g => g.InvolvedCompanies)
				.OnDelete(DeleteBehavior.Cascade);
		});

		// Company -> Company website
		builder.Entity<Company>()
			.HasMany(c => c.Websites)
			.WithOne(w => w.Company)
			.HasForeignKey(w => w.CompanyId)
			.OnDelete(DeleteBehavior.Cascade);

		//Game configuration
		builder.Entity<Game>(e =>
		{
			e.HasIndex(g => g.IgdbId).IsUnique();

			e.HasOne(g => g.Franchise).WithMany(f => f.Games);

			e.HasMany(g => g.AgeRatings).WithOne(ar => ar.Game).OnDelete(DeleteBehavior.Cascade);

			e.HasMany(g => g.Websites).WithOne(w => w.Game).OnDelete(DeleteBehavior.Cascade);

			e.Property(g => g.Name).UseCollation("C");
		});
	}
}