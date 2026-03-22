using Account_Data.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Account_Service.CognitoAuth
{
    public class AuthService
    {
        public static string GetToken(User user)
        {
            var claims = new List<Claim>()
                        {
                        new Claim("Email", user.Email,ClaimValueTypes.String),
                        new Claim("Name", $"{user.FirstName} {user.LastName}", ClaimValueTypes.String),
                        new Claim("UserId", user.Id.ToString(), ClaimValueTypes.Integer32),
                        new Claim("RoleId", user.RoleId.ToString(), ClaimValueTypes.Integer32),
                        new Claim("CompanyId", user.CompanyId.ToString(), ClaimValueTypes.Integer32),
                        new Claim("BranchId", user.BranchId.ToString(), ClaimValueTypes.Integer32)
                    };
            DateTime tokenExpiry = DateTime.UtcNow.AddMinutes(Convert.ToDouble(AppConnectionConfig.Expiry));
            return new JwtSecurityTokenHandler().WriteToken(GetJwtToken(claims, tokenExpiry));
        }
        private static JwtSecurityToken GetJwtToken(IEnumerable<Claim> claims, DateTime tokenExpiry)
        {
            string apiKey = AppConnectionConfig.ApiKey;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(apiKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                            issuer: AppConnectionConfig.Issuer,
                            audience: AppConnectionConfig.Audience,
                            claims: claims,
                            expires: tokenExpiry,
                            signingCredentials: creds);
            return token;
        }
        public static (string, DateTime) GenerateRefreshToken()
        {
            string refreshToken = string.Empty;
            var objRandom = new Random();
            for (int i = 0; i < 31; i++)
            {
                refreshToken = String.Concat(refreshToken, objRandom.Next(10).ToString());
            }
            byte[] bytes = Encoding.UTF8.GetBytes(refreshToken);
            refreshToken = Convert.ToBase64String(bytes);
            return (refreshToken, DateTime.UtcNow.AddMinutes(Convert.ToDouble(AppConnectionConfig.RefreshTokenExpiry)));
        }
    }
}
