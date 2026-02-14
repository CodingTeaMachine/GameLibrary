using System.ComponentModel.DataAnnotations;

namespace API.Domain.User.Auth.Models.Dto;

public class RegistrationDto
{
    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }

    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }

    [Required]
    public required string Username { get; set; }
}