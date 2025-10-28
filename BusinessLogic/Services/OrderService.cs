using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;
using BusinessLogic.Interfaces.Services;

namespace BusinessLogic.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, ICartRepository cartRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public async Task<bool> CreateOrderAsync(Order order, int[] productIds, int[] quantities, int userId)
        {
            var details = new List<OrderDetail>();
            decimal total = 0;

            for (int i = 0; i < productIds.Length; i++)
            {
                var product = await _productRepository.GetById(productIds[i]);
                if (product == null) continue;

                var price = product.Price * quantities[i];
                total += price;

                details.Add(new OrderDetail
                {
                    ProductId = product.Id,
                    Quantity = quantities[i],
                    Price = product.Price
                });
            }

            order.UserId = userId;
            order.OrderDate = DateTime.UtcNow;
            order.Total = total;
            order.OrderStatus = "Очікує підтвердження";

            var created = await _orderRepository.CreateAsync(order, details);

            if (created)
                await _cartRepository.ClearCartAsync(userId);

            return created;
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId)
        {
            return await _orderRepository.GetUserOrdersAsync(userId);
        }
    }
}
