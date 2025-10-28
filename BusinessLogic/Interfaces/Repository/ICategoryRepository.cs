using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Repository
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<IEnumerable<Product>> GetByIdWithProductsAsync(int categoryId);
    }
}
