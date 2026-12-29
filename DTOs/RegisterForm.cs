using System.ComponentModel.DataAnnotations;

namespace TouchlineFpl.DTOs;

public class RegisterForm
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = "";

    [Required, MinLength(8), MaxLength(64)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}