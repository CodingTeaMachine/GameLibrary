using Backend.Data;
using Backend.Domain.User.Auth.Dto;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Detail.Dto;
using Backend.Exceptions.HttpError;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Domain.User.Auth;

public class AuthService(
    UserManager<IdentityUser> userManager, 
    IUserDetailService userDetailService,
    GameLibraryDbContext dbContext
    ) : IAuthService
{
    
    public async Task Register(RegistrationDto dto)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        
        //Username is used for logging in, so for doing email logins, UserName is set to email
        var user = new IdentityUser {UserName = dto.Email, Email = dto.Email};
        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            throw new ApiException(message: "Error creating user", details: result.Errors.Select(error => error.Description).ToList());
        }

        var userDetail = new CreateUserDetailDto
        {
            UserId = user.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserName = dto.Username,
        };

        try
        {
            await userDetailService.CreateAsync(userDetail);
            await transaction.CommitAsync();
        }
        catch (DbUpdateException e)
        {
            await transaction.RollbackAsync();
            throw new ApiException(e.Message);
        }

    }
}