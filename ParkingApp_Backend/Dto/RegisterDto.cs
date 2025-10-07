using System.ComponentModel.DataAnnotations;

namespace ParkingApp.Dto;

public class RegisterDto
{
    [Required]
    [EmailAddress(ErrorMessage = "Wrong email format")]
    public string Email { get; set; }

    [Required] [MinLength(6)] public string Password { get; set; }
}