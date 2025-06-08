using Backend.Domain.User;
using Backend.Domain.User.Detail;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class GameLibraryDbContext(DbContextOptions<GameLibraryDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    
    public DbSet<UserDetail> UserDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<UserDetail>()
            .HasOne(ud => ud.User)
            .WithOne()
            .HasForeignKey<UserDetail>(ud => ud.UserId);
        
    }
}