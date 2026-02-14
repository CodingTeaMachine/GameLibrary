using API.Domain.LibraryProvider.Models;
using API.Domain.LibraryProvider.Models.Dto;

namespace API.Data.Converters;

public static class LibraryProviderToDtoConverter
{
    public static LibraryProviderResponseDto Convert(LibraryProvider libraryProvider)
    {
        return new LibraryProviderResponseDto(libraryProvider.Id, libraryProvider.Name);
    }
}