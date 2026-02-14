using API.Domain.User.Session.Dto;

namespace API.Domain.User.Session.Services;

public interface IGetUserService
{
	public Task<GetUserResponse> Handle();
}