using Backend.Domain.LibraryProviders;

namespace Backend.Data.Seeders;

public static class LibraryProviderSeeder
{
    public static LibraryProvider[] LibraryProviderSeed { get; set; } =
    [
        new() { Id = LibraryProviders.Steam, Name = "Steam", CreatedAt = DateTime.UtcNow }
    ];
}