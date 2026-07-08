using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Interfaces;
using System;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controladores
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                await _authService.RegisterAsync(dto);
                return StatusCode(201, new { message = "Registration success" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                
                return Ok(new
                {
                    token = result.Token,
                    role = result.Role
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            _authService.Logout();
            return Ok(new { message = "Logout success" });
        }
    }
}