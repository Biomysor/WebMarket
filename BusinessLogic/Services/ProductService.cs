using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;
using BusinessLogic.Interfaces.Services;

namespace BusinessLogic.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await _productRepository.Select();
        }
        public async Task<Product?> GetProductDetailsAsync(int id)
        {
            return await _productRepository.GetByIdWithReviews(id);
        }

        public async Task<IEnumerable<Product>> SelectByFilter(string filter)
        {
            return await _productRepository.SelectByFilter(filter);
        }
    }
}
