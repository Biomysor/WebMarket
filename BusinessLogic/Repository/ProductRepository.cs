using AutoMapper;
using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;

namespace BusinessLogic.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly DBLayer.Interfaces.IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductRepository(IMapper mapper, DBLayer.Interfaces.IProductRepository productRepository)
        {
            _mapper = mapper;
            _productRepository = productRepository;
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
            var product = await _productRepository.GetById(id);
            return _mapper.Map<Product>(product);
        }
        public async Task<Product?> GetByIdWithReviews(int id)
        {
            var product = await _productRepository.GetByIdWithReviews(id);
            return _mapper.Map<Product>(product);
        }
        public async Task<IEnumerable<Product>> Select()
        {
            var productsFromDb = await _productRepository.Select();

            var products = _mapper.Map<IEnumerable<Product>>(productsFromDb);

            return products;
        }
        public async Task<IEnumerable<Product>> SelectByFilter(string filter)
        {
            var filteredProductsFromDb = await _productRepository.SelectByFilter(filter);
            var filteredproduct = _mapper.Map<IEnumerable<Product>>(filteredProductsFromDb);

            return filteredproduct;
        }
        public Task<Product> Update(Product entity)
        {
            throw new NotImplementedException();
        }
    }
}
