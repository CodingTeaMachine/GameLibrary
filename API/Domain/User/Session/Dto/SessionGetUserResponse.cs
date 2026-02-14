using API.Domain.LibraryProvider.Models.Dto;

namespace API.Domain.User.Session.Dto;

public class SessionGetUserResponse
{
    public required string UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public string? Avatar { get; set; }
    public List<LibraryProviderResponseDto> ConnectedLibraryProviders { get; set; } = [];
}