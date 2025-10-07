namespace ParkingApp_Web.Dto;

public class LoginResultDto
{
    public string AccessToken { get; set; } = "";
    public string Username { get; set; } = "";
    public string RefreshToken { get; set; } = "";
}