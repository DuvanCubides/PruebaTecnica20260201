using Backend.Application.Contracts;
using Backend.Application.Models.Identity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Reflection;

namespace Backend.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] AuthRequest request)
        {
            try
            {
                return Ok(await _authService.Login(request));
            }
            catch (Exception ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }

        [HttpPost("signin")]
        [ProducesResponseType(typeof(AuthResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<AuthResponse>> SingIn([FromBody] RegistrationRequest request)
        {
            try
            {
                return Ok(await _authService.SignIn(request));
            }
            catch (Exception ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }

        [HttpPost("refreshToken")]
        [ProducesResponseType(typeof(AuthResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] TokenRequest request)
            => Ok(await _authService.RefreshToken(request));
    }
}
