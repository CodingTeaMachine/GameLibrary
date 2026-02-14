using API.Domain.LibraryProvider;
using API.Domain.LibraryProvider.Models;

namespace API.Data.Seeders;

public static class LibraryProviderSeeder
{
    public static LibraryProvider[] LibraryProviderSeed { get; set; } =
    [
        new() { Id = LibraryProviders.Steam, Name = "Steam", CreatedAt = DateTime.UtcNow }
    ];
}