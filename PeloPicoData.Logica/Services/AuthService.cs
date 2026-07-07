using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistence.Interfaces;
using PeloPicoData.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            IUserRepository userRepository,
            IConfiguration configuration,
            IPasswordHasher passwordHasher,
            IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task RegisterAsync(RegisterDto dto)
        {
            if (await _userRepository.ExistsByEmailAsync(dto.Email))
                throw new InvalidOperationException("User already exists");

            var hashedPassword = _passwordHasher.HashPassword(dto.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Role = dto.Role,
                Name = dto.Name,
                Email = dto.Email,
                Password = hashedPassword,
                Phone = dto.Phone,
                Address = dto.Address,
                NIF = dto.NIF,
                LicenseNumber = string.Empty
            };

            await _userRepository.AddAsync(user);
        }

        public async Task<(string Token, string Role)> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new UnauthorizedAccessException();

            bool isPasswordValid = _passwordHasher.VerifyPassword(dto.Password, user.Password);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException();

            var token = GenerateJwtToken(user.Id, user.Email, user.Role);

            SetAuthCookie(token);

            return (token, user.Role);
        }

        public void Logout()
        {
            //var cookieDomain = _configuration["JwtSettings:Domain"];
            var context = _httpContextAccessor.HttpContext;

            if (context != null)
            {
                context.Response.Cookies.Append("master-token", "", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTime.Now.AddDays(-1),
                    //Domain = cookieDomain
                });
            }
        }

        public void SetAuthCookie(string token)
        {
            var cookieDomain = _configuration["JwtSettings:Domain"];
            var expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationMinutes"] ?? "120");
            var context = _httpContextAccessor.HttpContext;

            if (context != null)
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTime.Now.AddMinutes(expirationMinutes),
                    //Domain = cookieDomain //en caso de subirlo a producción con un dominio.
                };

                context.Response.Cookies.Append("master-token", token, cookieOptions);
            }
            else
            {
                throw new Exception("No HttpContext");
            }
        }

        private string GenerateJwtToken(Guid userId, string email, string role)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "120");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(expirationMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}