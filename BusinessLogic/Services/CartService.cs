using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;
using BusinessLogic.Interfaces.Services;

namespace BusinessLogic.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;

        public CartService(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<bool> AddToCartAsync(ShoppingCart cart)
        {
            return await _cartRepository.Create(cart);
        }

        public async Task<IEnumerable<ShoppingCart>> GetProductsFromCartAsync(int userId)
        {
            return await _cartRepository.SelectByUserId(userId);
        }
    }
}
