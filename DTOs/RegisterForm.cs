using System.ComponentModel.DataAnnotations;

namespace TouchlineFpl.DTOs;

public class RegisterForm
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = "";

    [Required, MinLength(8), MaxLength(64)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9\s]).{8,64}$",
        ErrorMessage = "Password must be at least 8 characters with 1 uppercase letter, 1 lowercase letter, and 1 special character.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}