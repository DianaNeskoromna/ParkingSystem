using System.IdentityModel.Tokens.Jwt;

namespace ParkingAppMaui.Utils;

public class JwtHelper
{
    public static bool IsTokenValid(string token)
    {
        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
            return false;

        var jwt = handler.ReadJwtToken(token);
        var exp = jwt.Payload.Exp;

        if (exp == null)
            return false;

        var expirationTime = DateTimeOffset.FromUnixTimeSeconds((long)exp).UtcDateTime;
        return expirationTime > DateTime.UtcNow;
    }
}