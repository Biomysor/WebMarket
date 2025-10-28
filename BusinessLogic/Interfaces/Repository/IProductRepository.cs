using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Repository
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        Task<Product?> GetByIdWithReviews(int id);
        Task<IEnumerable<Product>> SelectByFilter(string filter);
    }
}
