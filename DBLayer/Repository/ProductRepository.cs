using DBLayer.Entities;
using DBLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly EMarketContext _context;

        public ProductRepository(EMarketContext context)
        {
            _context = context;
        }

        public Task<bool> Create(Product entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(Product entity)
        {
            throw new NotImplementedException();
        }

        public async Task<Product?> GetById(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<Product?> GetByIdWithReviews(int id)
        {
            return await _context.Products
                .Include(p => p.Reviews)
                    .ThenInclude(u => u.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<IEnumerable<Product>> Select()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<IEnumerable<Product>> SelectByFilter(string filter)
        {
            if (filter == "price_asc")
            {
                return await _context.Products.OrderBy(p => p.Price).ToListAsync();
            }
            else if (filter == "price_desc")
            {
                return await _context.Products.OrderByDescending(p => p.Price).ToListAsync();
            }
            else
            {
                return await _context.Products.ToListAsync();
            }

        }

        public Task<Product> Update(Product entity)
        {
            throw new NotImplementedException();
        }
    }
}
