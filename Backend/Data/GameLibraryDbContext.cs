using Backend.Domain.User;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Session;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class GameLibraryDbContext(DbContextOptions<GameLibraryDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    
    public DbSet<UserDetail> UserDetails { get; set; }
    public DbSet<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // UserDetail -> ApplicationUser
        builder.Entity<UserDetail>()
            .HasOne(ud => ud.User)
            .WithOne(u => u.UserDetail)
            .HasForeignKey<UserDetail>(ud => ud.UserId);

        // ApplicationUser -> UserDetail
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.UserDetail)
            .WithOne(u => u.User)
            .HasForeignKey<ApplicationUser>(u => u.UserDetailId);
        
        // InvalidatedRefreshToken -> ApplicationUser
        builder.Entity<InvalidatedRefreshToken>()
            .HasOne(irt => irt.User)
            .WithMany(u => u.InvalidatedRefreshTokens)
            .HasForeignKey(irt => irt.UserId);
    }
}