namespace ParkingApp.Dto;

public class LoginResultDto
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public string Username { get; set; }
}