using Komp1JWT.CQRS.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyMediator.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Komp1JWT.CQRS.CommandList
{
    public class AuthCommand : IRequest<string>
    {
        public required LoginData LoginData { get; set; }
        public class AuthCommandHandler : IRequestHandler<AuthCommand, string>
        {
            private readonly ItCompany1135Context db;

            public AuthCommandHandler(ItCompany1135Context db)
            {
                this.db = db;
            }
            

            public async Task<string> HandleAsync(AuthCommand request, CancellationToken ct)
            {
                var client = await db.Clients.FirstOrDefaultAsync(s => s.Login == request.LoginData.Login
               && s.Password == request.LoginData.Password);


                var claims = new List<Claim> {
                new Claim(ClaimValueTypes.Sid, client.Sid),
            };

                var jwt = new JwtSecurityToken(
                        issuer: AuthOptions.ISSUER,
                        audience: AuthOptions.AUDIENCE,
                        claims: claims,
                        expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(10)),
                        signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));

                string token = new JwtSecurityTokenHandler().WriteToken(jwt);
                return token;
            }
        }
    }
}
