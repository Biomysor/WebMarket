using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;
using BusinessLogic.Interfaces.Services;

namespace BusinessLogic.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _categoryRepository.Select();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _categoryRepository.GetByIdWithProductsAsync(categoryId);
        }

    }
}
