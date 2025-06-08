using Backend.Domain.User.Detail.Dto;

namespace Backend.Domain.User.Detail;

public interface IUserDetailService
{
    public Task CreateAsync(CreateUserDetailDto dto);
    
    public Task<UserDetail?> GetAsync(string userId);
}