using OnlineBookStore.Interfaces;
using OnlineBookStore.Models;

namespace OnlineBookStore.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<string> Register(User user)
        {
            var existingUser = await _authRepository.GetUserByEmail(user.Email);

            if (existingUser != null)
            {
                return "User Already Exists";
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            await _authRepository.AddUser(user);

            return "Registration Successful";
        }

        public async Task<string?> Login(string email, string password)
        {
            var user = await _authRepository.GetUserByEmail(email);

            if (user == null)
            {
                return null;
            }

            bool isValid =
                BCrypt.Net.BCrypt.Verify(password, user.Password);

            if (!isValid)
            {
                return null;
            }

            // JWT Token Logic will be added later
            return "Login Successful";
        }
    }
}