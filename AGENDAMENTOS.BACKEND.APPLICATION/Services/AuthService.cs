/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Users;
using Microsoft.Extensions.Configuration;




namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class AuthService : IAuthService
    {
        private readonly List<User> _users;
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;

            _users = new List<User>
            {
                new User {Id=1, Username="admin", Password="12345", Role="Admin"}
            };
        }
        public AuthResut? Login(string Username, string Password)
        {
            var user = _users.FirstOrDefault(u =>
            u.Username == Username && u.Password == Password);

            if(user == null)
            {
                return null;
            }
            return new AuthResut
            {
                Username = user.Username,
                Role = user.Role
            };
        }


    }
}*/