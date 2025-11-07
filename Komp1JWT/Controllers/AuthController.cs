using Komp1JWT.CQRS.CommandList;
using Komp1JWT.CQRS.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Komp1JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator mediator;
        public AuthController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("Auth")]
        public async Task<ActionResult<string>> AuthCommand(LoginData loginData)
        {
            try
            {
                var command = new AuthCommand { LoginData = loginData };
                var result = await mediator.SendAsync(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка: {ex.Message}");
            }

        }
    }
}
