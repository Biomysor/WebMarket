using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Services
{
    public interface IOrderService
    {
        Task<bool> CreateOrderAsync(Order order, int[] productIds, int[] quantities, int userId);
        Task<IEnumerable<Order>> GetUserOrdersAsync(int userId);
    }
}
