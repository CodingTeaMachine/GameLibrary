using Backend.Data;
using Backend.Domain.User.Detail.Dto;
using Microsoft.EntityFrameworkCore;

namespace Backend.Domain.User.Detail;

public class UserDetailService(GameLibraryDbContext dbContext) : IUserDetailService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="dto"></param>
    /// <exception cref="DbUpdateException"></exception>
    public async Task<UserDetail> CreateAsync(CreateUserDetailDto dto)
    {
        var userDetail = new UserDetail
        {
            UserId = dto.UserId,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserName = dto.UserName,
            RegisteredAt = DateTime.UtcNow,
        };

        await dbContext.UserDetails.AddAsync(userDetail);
        await dbContext.SaveChangesAsync();

        return userDetail;
    }

    public Task<UserDetail?> GetAsync(string userId)
    {
        return dbContext.UserDetails.FirstOrDefaultAsync(ud => ud.UserId == userId);
    }
}

