using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Auth;

public sealed class LoginRequestDto
{
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}