using Microsoft.Extensions.Configuration;

using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;

using System.Security.Claims;

using System.Text;

namespace VisualSoftechApi.Services

{

    public class JwtService

    {

        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)

        {

            _config = config;

        }

        public string GenerateToken(string username)

        {

            var jwt = _config.GetSection("Jwt");

            var key = Encoding.UTF8.GetBytes(jwt["Key"]);

            var issuer = jwt["Issuer"];

            var audience = jwt["Audience"];

            var claims = new[]

            {

                new Claim(ClaimTypes.Name, username)

            };

            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(

                issuer,

                audience,

                claims,

                expires: DateTime.UtcNow.AddMinutes(120),

                signingCredentials: creds

            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

    }

}