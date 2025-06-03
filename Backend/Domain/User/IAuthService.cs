using Backend.Domain.User.Dto;

namespace Backend.Domain.User;

public interface IAuthService
{
    Task Register(RegistrationDto dto);
}