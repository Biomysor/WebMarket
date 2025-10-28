using DBLayer.Entities;

namespace DBLayer.Interfaces
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<IEnumerable<Product>> GetByIdWithProducts(int categoryId);
    }
}
