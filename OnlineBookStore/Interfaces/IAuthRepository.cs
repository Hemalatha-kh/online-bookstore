using OnlineBookStore.Models;

namespace OnlineBookStore.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task AddUser(User user);
    }
}