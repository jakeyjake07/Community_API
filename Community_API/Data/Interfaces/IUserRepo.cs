using Community_API.Data.Entities;

namespace Community_API.Data.Interfaces
{
    public interface IUserRepo
    {
        Task<User?> GetUserById(int id);
        Task<User?> GetUserByUsername(string username);
        Task<bool> UsernameExists(string username);
        Task<bool> EmailExists(string email);
        Task<User> Create(User user);
        Task<User> Update(User user);
        Task<bool> Delete(int id);
    }
}
