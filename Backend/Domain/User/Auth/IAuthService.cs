using Backend.Domain.User.Auth.Dto;

namespace Backend.Domain.User.Auth;

public interface IAuthService
{
    Task Register(RegistrationDto dto);
}