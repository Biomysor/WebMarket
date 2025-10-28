using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Repository
{
    public interface ICartRepository : IBaseRepository<ShoppingCart>
    {
        Task ClearCartAsync(int userId);
        Task<IEnumerable<ShoppingCart>> SelectByUserId(int userId);
    }
}
