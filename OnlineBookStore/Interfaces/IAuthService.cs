using OnlineBookStore.Models;

namespace OnlineBookStore.Interfaces
{
    public interface IAuthService
    {
        Task<string> Register(User user);
        Task<string?> Login(string email, string password);
    }
}  