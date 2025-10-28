using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;
using BusinessLogic.Interfaces.Services;

namespace BusinessLogic.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> CreateUser(User entity)
        {
            var existingUser = await _userRepository.GetByEmail(entity.Email);
            if (existingUser != null)
            {
                return false;
            }

            entity.PasswordHash = PasswordHasher.HashPassword(entity.PasswordHash);
            return await _userRepository.Create(entity);
        }

        public async Task<User?> Authenticate(string email, string password)
        {
            var user = await _userRepository.GetByEmail(email);
            if (user == null)
            {
                return null;
            }

            bool isCorrectPassword = PasswordHasher.IsCorrectPassword(user, password);
            if (!isCorrectPassword)
            {
                return null;
            }
            return user;
        }

        public async Task<User?> GetByEmail(string email)
        {
            return await _userRepository.GetByEmail(email);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetById(id);
            if (user == null)
            {
                return null;
            }
            return user;
        }

        public async Task<User> RedactProfileAsycn(User entity)
        {
            return await _userRepository.Update(entity);
        }
    }
}
