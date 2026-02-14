using API.Domain.User.Auth.Models.Dto;

namespace API.Domain.User.Auth.Services;

public interface IAuthService
{
    Task Register(RegistrationDto dto);
}