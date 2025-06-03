using Backend.Data;
using Backend.Domain.User.Dto;
using Backend.Exceptions.HttpError;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Domain.User;

public class AuthService(UserManager<IdentityUser> userManager, GameLibraryDbContext dbContext) : IAuthService
{
    
    public async Task Register(RegistrationDto dto)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        
        var user = new IdentityUser {UserName = dto.Username, Email = dto.Email};
        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            throw new ApiException(message: "Error creating user", details: result.Errors.Select(error => error.Description).ToList());
        }

        var userDetail = new UserDetail
        {
            UserId = user.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            RegisteredAt = DateTime.Now.ToUniversalTime()
        };

        try
        {
            await dbContext.UserDetails.AddAsync(userDetail);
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