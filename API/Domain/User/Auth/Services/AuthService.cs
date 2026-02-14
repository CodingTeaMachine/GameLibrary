using API.Data;
using API.Domain.User.Auth.Models.Dto;
using API.Domain.User.Detail;
using API.Domain.User.Detail.Models.Dto;
using API.Domain.User.Detail.Services;
using API.Exceptions.HttpError;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.Auth.Services;

public class AuthService(
    UserManager<ApplicationUser.Models.ApplicationUser> userManager,
    IUserDetailService userDetailService,
    GameLibraryDbContext dbContext
) : IAuthService
{
    public async Task Register(RegistrationDto dto)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        
        var userExists = await userManager.Users.AnyAsync(u => u.UserName == dto.Email);
        if (userExists)
        {
            await transaction.RollbackAsync();
            throw new ApiException(message: "The email address is already taken!");
        }

        //Username is used for logging in, so for doing email logins, UserName is set to email
        var user = new ApplicationUser.Models.ApplicationUser { UserName = dto.Email, Email = dto.Email };
        
        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            throw new ApiException(message: "Error creating user",
                details: result.Errors.Select(error => error.Description).ToList());
        }

        var userDetailToCreate = new CreateUserDetailDto
        {
            UserId = user.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserName = dto.Username,
        };

        try
        {
            var userDetail = await userDetailService.CreateAsync(userDetailToCreate);

            user.UserDetailId = userDetail.Id;

            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException e)
        {
            await transaction.RollbackAsync();
            throw new ApiException(e.Message);
        }
    }
}