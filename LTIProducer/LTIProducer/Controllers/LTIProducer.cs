// Producer: LTI Tool Provider
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

[ApiController]
[Route("lti13/launch")]
public class Lti13LaunchController : ControllerBase
{
    [HttpPost]
    public IActionResult Launch([FromForm] string id_token)
    {
        var secret = "demo-secret-test1-demo-secret-test1";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

        var handler = new JwtSecurityTokenHandler();
        try
        {
            handler.ValidateToken(id_token, new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateLifetime = false
            }, out var validatedToken);

            var jwt = (JwtSecurityToken)validatedToken;
            var user = jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            Console.WriteLine($"This details comes from consumer -> { jwt}");
            Console.WriteLine($"✅ Tool Launch Success — Welcome: {user}");
            return Ok($"✅ Tool Launch Success — Welcome: {user}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Token invalid: " + ex.Message);
            return Unauthorized("❌ Token invalid: " + ex.Message);
        }
    }
}
