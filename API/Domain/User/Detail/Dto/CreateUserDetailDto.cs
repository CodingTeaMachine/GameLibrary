namespace Backend.Domain.User.Detail.Dto;

public class CreateUserDetailDto
{
    public required string UserId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string UserName { get; set; }
}