using DBLayer.Entities;
using DBLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly EMarketContext _context;

        public UserRepository(EMarketContext context)
        {
            _context = context;
        }
        public async Task<bool> Create(User entity)
        {
            await _context.Users.AddAsync(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public Task<bool> Delete(User entity)
        {
            throw new NotImplementedException();
        }

        public async Task<User?> GetById(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

        }
        public async Task<User?> GetByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public Task<IEnumerable<User>> Select()
        {
            throw new NotImplementedException();
        }

        public async Task<User> Update(User entity)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == entity.Id);
            if (existingUser == null)
                throw new Exception("User not found");

            existingUser.Fname = entity.Fname;
            existingUser.Lname = entity.Lname;
            existingUser.Email = entity.Email;
            existingUser.Address = entity.Address;
            existingUser.Phone = entity.Phone;

            await _context.SaveChangesAsync();
            return existingUser;
        }
    }
}
