namespace API.Domain.User.Detail.Models.Dto;

public class CreateUserDetailDto
{
    public required string UserId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string UserName { get; set; }
}