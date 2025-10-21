using Techbodia.API.Models;

namespace Techbodia.API.Repositorys
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(Guid id);
        Task CreateAsync(User user);
    }
}
