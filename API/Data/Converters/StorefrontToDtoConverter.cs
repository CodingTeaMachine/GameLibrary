using API.Domain.Storefront.Models;
using API.Domain.Storefront.Models.Dto;

namespace API.Data.Converters;

public static class StorefrontToDtoConverter
{
    public static StorefrontResponseDto Convert(Storefront storefront)
    {
        return new StorefrontResponseDto(storefront.Id, storefront.Name, storefront.UrlName);
    }
}