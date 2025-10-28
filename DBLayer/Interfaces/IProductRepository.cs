using DBLayer.Entities;

namespace DBLayer.Interfaces
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        public Task<Product?> GetByIdWithReviews(int id);
        Task<IEnumerable<Product>> SelectByFilter(string filter);
    }
}
