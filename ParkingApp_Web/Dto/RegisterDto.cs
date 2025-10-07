using System.ComponentModel.DataAnnotations;

namespace ParkingApp.Model;

public class RegisterDto
{
    [Required]
    [EmailAddress(ErrorMessage = "Wrong email format")]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}