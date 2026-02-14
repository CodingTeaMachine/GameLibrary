using API.Domain.User.Detail.Models;
using API.Domain.User.Detail.Models.Dto;

namespace API.Domain.User.Detail.Services;

public interface IUserDetailService
{
    public Task<UserDetail> CreateAsync(CreateUserDetailDto dto);

    public Task<UserDetail?> GetAsync(string userId);
}