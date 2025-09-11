using Backend.Data.Seeders;
using Backend.Domain.LibraryProviders;
using Backend.Domain.LibraryProviders.Logins;
using Backend.Domain.User;
using Backend.Domain.User.ApplicationUser;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Session;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class GameLibraryDbContext(DbContextOptions<GameLibraryDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<UserDetail> UserDetails { get; set; }
    public DbSet<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; }
    public DbSet<LibraryProvider> LibraryProviders { get; set; }
    public DbSet<LibraryProviderLogin> LibraryProviderLogins { get; set; }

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


        // LibraryProviderLogin -> ApplicationUser
        builder.Entity<LibraryProviderLogin>()
            .HasOne(lpl => lpl.User)
            .WithMany(u => u.LibraryProviderLogins)
            .HasForeignKey(lpl => lpl.UserId);

        // LibraryProviderLogin -> LibraryProvider
        builder.Entity<LibraryProviderLogin>()
            .HasOne(lpl => lpl.LibraryProvider)
            .WithMany(lp => lp.LibraryProviderLogins)
            .HasForeignKey(lpl => lpl.LibraryProviderId);

        // LibraryProvider data
        builder.Entity<LibraryProvider>()
            .HasData(LibraryProviderSeeder.LibraryProviderSeed);

        // LibraryProviderLogin IsDeleted default value
        builder.Entity<LibraryProviderLogin>()
            .Property(lpl => lpl.IsDeleted)
            .HasDefaultValue(false);
        
        // LibraryProviderLogin CreatedAt default value
        builder.Entity<LibraryProviderLogin>()
            .Property(lpl => lpl.CreatedAt)
            .HasDefaultValue(DateTime.UtcNow);

    }
}