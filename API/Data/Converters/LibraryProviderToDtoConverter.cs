using Backend.Domain.LibraryProviders;

namespace Backend.Data.Converters;

public static class LibraryProviderToDtoConverter
{
    public static LibraryProviderResponseDto Convert(LibraryProvider libraryProvider)
    {
        return new LibraryProviderResponseDto
        {
            Id = libraryProvider.Id,
            Name = libraryProvider.Name
        };
    }
}