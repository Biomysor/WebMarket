using DBLayer.Entities;

namespace DBLayer.Interfaces
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<bool> CreateAsync(Order order, List<OrderDetail> details);
        Task<IEnumerable<Order>> GetUserOrdersAsync(int userId);
    }
}
