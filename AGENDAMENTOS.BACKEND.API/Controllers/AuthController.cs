/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Users;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
//using AGENDAMENTOS.BACKEND.API.Requests;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata.Ecma335;

namespace AGENDAMENTOS.BACKEND.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;

        private readonly List<User> _users = new()
        {
            new User { Username ="admin", Password = "1234", Role ="Admin", Id = 1}
        };

        public AuthController(IConfiguration configuration, IAuthService authService)
        {
            _configuration = configuration;
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var authResult = _authService.Login(request.Username, request.Password);
            if (authResult == null)
            {
                return Unauthorized("Usuario ou senha invalidos");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, authResult.Username),
                new Claim(ClaimTypes.Role, authResult.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
             issuer: _configuration["Jwt:Issuer"],
             audience: _configuration["Jwt:Audience"],
             claims: claims,
             expires: DateTime.Now.AddHours(2),
             signingCredentials: creds
            );
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo
            });

        }

        public class LoginRequest
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

    }
}*/