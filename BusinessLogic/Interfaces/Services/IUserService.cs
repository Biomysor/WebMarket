using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Services
{
    public interface IUserService
    {
        public Task<bool> CreateUser(User entity);
        public Task<User?> Authenticate(string email, string password);

        public Task<User?> GetUserByIdAsync(int id);

        public Task<User?> GetByEmail(string email);
        public Task<User> RedactProfileAsycn(User user);
    }
}
