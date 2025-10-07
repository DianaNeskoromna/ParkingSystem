using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ParkingApp.Config;
using ParkingApp.Dto;
using ParkingApp.Utils;

namespace ParkingApp.Controller;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly JwtUtils _jwtUtils;

    public AuthController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, JwtUtils jwtUtils)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _jwtUtils = jwtUtils;
    }
    
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesType(typeof(string))]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = new IdentityUser { UserName = model.Email, Email = model.Email };
        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        await _userManager.AddToRoleAsync(user, "user");
        return Ok("User registered");
    }
    
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesType(typeof(LoginResultDto))]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return Unauthorized("User not found");

        var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
        if (!passwordValid)
            return Unauthorized("Invalid credentials");

        var token = await _jwtUtils.GenerateJwtToken(user);
        var refreshToken = Guid.NewGuid().ToString();
        await _userManager.SetAuthenticationTokenAsync(user, "MyApp", "RefreshToken", refreshToken);

        return Ok(new { accessToken = token, username = user.UserName, refreshToken });
    }
    
    [HttpPost("logout")]
    [Authorize]
    [ProducesType(typeof(string))]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok("Logged out");
    }

    [HttpPost("desktop-login")]
    [AllowAnonymous]
    [ProducesType(typeof(LoginResultDto))]
    public async Task<IActionResult> DesktopLogin()
    {
        var desktopUser = await _userManager.FindByNameAsync("desktop-user");
        if (desktopUser == null)
        {
            desktopUser = new IdentityUser { UserName = "desktop-user" };
            await _userManager.CreateAsync(desktopUser);
            await _userManager.AddToRoleAsync(desktopUser, "desktop");
        }

        var token = await _jwtUtils.GenerateJwtToken(desktopUser);
        var refreshToken = Guid.NewGuid().ToString();
        await _userManager.SetAuthenticationTokenAsync(desktopUser, "MyApp", "RefreshToken", refreshToken);

        return Ok(new LoginResultDto { AccessToken = token, Username = desktopUser.UserName, RefreshToken = refreshToken});
    }
    
    [HttpPost("refresh")]
    [ProducesType(typeof(LoginResultDto))]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshRequestDto model)
    {
        var user = await _userManager.FindByNameAsync(model.Username);
        if (user == null)
            return Unauthorized();

        var storedRefresh = await _userManager.GetAuthenticationTokenAsync(user, "MyApp", "RefreshToken");
        if (storedRefresh != model.RefreshToken)
            return Unauthorized("Invalid refresh token");

        var newAccessToken = await _jwtUtils.GenerateJwtToken(user);
        return Ok(new LoginResultDto
        {
            AccessToken = newAccessToken,
            RefreshToken = model.RefreshToken,
            Username = user.UserName
        });
    }
}
