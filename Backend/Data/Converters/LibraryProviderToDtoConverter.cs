using Backend.Domain.LibraryProviders;

namespace Backend.Data.Converters;

public static class LibraryProviderToDtoConverter
{
    public static LibraryProviderResponseDTO Convert(LibraryProvider libraryProvider)
    {
        return new LibraryProviderResponseDTO
        {
            Id = libraryProvider.Id,
            Name = libraryProvider.Name
        };
    }
}