using DBLayer.Entities;
using DBLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly EMarketContext _context;

        public CartRepository(EMarketContext context)
        {
            _context = context;
        }

        public async Task ClearCartAsync(int userId)
        {
            var items = _context.ShoppingCarts.Where(c => c.UserId == userId);
            _context.ShoppingCarts.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Create(ShoppingCart entity)
        {
            await _context.AddAsync(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public Task<bool> Delete(ShoppingCart entity)
        {
            throw new NotImplementedException();
        }

        public Task<ShoppingCart?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ShoppingCart>> GetCartByUserIdAsync(int userId)
        {
            return await _context.ShoppingCarts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShoppingCart>> Select()
        {
            return await _context.ShoppingCarts
                .Include(x => x.Product)
                .Include(x => x.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShoppingCart>> SelectByUserId(int userId)
        {
            return await _context.ShoppingCarts
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .ToListAsync();
        }

        public Task<ShoppingCart> Update(ShoppingCart entity)
        {
            throw new NotImplementedException();
        }
    }
}
