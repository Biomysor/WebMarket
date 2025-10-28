using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Services
{
    public interface ICartService
    {
        Task<bool> AddToCartAsync(ShoppingCart cart);
        Task<IEnumerable<ShoppingCart>> GetProductsFromCartAsync(int userId);
    }
}
