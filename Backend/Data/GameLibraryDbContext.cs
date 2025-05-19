using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class GameLibraryDbContext(DbContextOptions<GameLibraryDbContext> options) : DbContext(options)
{
    
}