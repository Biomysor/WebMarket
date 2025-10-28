using DBLayer.Entities;
using DBLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DBLayer.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly EMarketContext _context;

        public OrderRepository(EMarketContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateAsync(Order order, List<OrderDetail> details)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            foreach (var detail in details)
            {
                detail.OrderId = order.Id;
                await _context.OrderDetails.AddAsync(detail);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
        public Task<bool> Create(Order entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(Order entity)
        {
            throw new NotImplementedException();
        }

        public Task<Order?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Order>> Select()
        {
            throw new NotImplementedException();
        }

        public Task<Order> Update(Order entity)
        {
            throw new NotImplementedException();
        }
    }
}
