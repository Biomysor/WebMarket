using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Services
{
    public interface IProductService
    {
        public Task<IEnumerable<Product>> GetAllProducts();
        public Task<Product?> GetProductDetailsAsync(int id);
        Task<IEnumerable<Product>> SelectByFilter(string filter);
    }
}
