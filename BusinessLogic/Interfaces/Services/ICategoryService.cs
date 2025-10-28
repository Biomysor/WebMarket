using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        public Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    }
}
