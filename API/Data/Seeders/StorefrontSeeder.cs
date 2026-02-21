using API.Domain.Storefront;
using API.Domain.Storefront.Models;

namespace API.Data.Seeders;

public static class StorefrontSeeder
{
    public static Storefront[] StorefrontSeed { get; } =
    [
        new() { Id = Storefronts.Steam, UrlName = "steam", Name = "Steam", LibraryType = StorefrontType.SyncedSupported}
    ];
}