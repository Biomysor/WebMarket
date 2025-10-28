using DBLayer.Entities;

namespace DBLayer.Interfaces
{
    public interface ICartRepository : IBaseRepository<ShoppingCart>
    {
        Task<IEnumerable<ShoppingCart>> SelectByUserId(int userId);
        Task ClearCartAsync(int userId);
        Task<IEnumerable<ShoppingCart>> GetCartByUserIdAsync(int userId);
    }
}
