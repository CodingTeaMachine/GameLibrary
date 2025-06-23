namespace Backend.Domain.User.Session.Dto;

public class LogoutRequest
{
    public required string RefreshToken { get; set; }
}