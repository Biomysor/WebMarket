using AutoMapper;
using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;

namespace BusinessLogic.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DBLayer.Interfaces.ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryRepository(IMapper mapper, DBLayer.Interfaces.ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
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
        public async Task<IEnumerable<Product>> GetByIdWithProductsAsync(int categoryId)
        {
            var categoryWithProducts = await _categoryRepository.GetByIdWithProducts(categoryId);
            return _mapper.Map<IEnumerable<Product>>(categoryWithProducts);
        }

        public async Task<IEnumerable<Category>> Select()
        {
            var categories = await _categoryRepository.Select();
            return _mapper.Map<IEnumerable<Category>>(categories);
        }

        public Task<Category> Update(Category entity)
        {
            throw new NotImplementedException();
        }
    }
}
