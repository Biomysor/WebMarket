using DBLayer.Entities;
using DBLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly EMarketContext _context;

        public CategoryRepository(EMarketContext context)
        {
            _context = context;
        }

        public Task<bool> Create(Category entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(Category entity)
        {
            throw new NotImplementedException();
        }

        public Task<Category?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Product>> GetByIdWithProducts(int categoryId)
        {
            var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

            return category?.Products ?? new List<Product>();
        }

        public async Task<IEnumerable<Category>> Select()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public Task<Category> Update(Category entity)
        {
            throw new NotImplementedException();
        }
    }
}
