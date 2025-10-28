using DBLayer.Entities;
using DBLayer.Interfaces;

namespace DBLayer.Repository
{
    public class OrderDetailsRepository : IOrderDetailsRepository
    {
        private readonly EMarketContext _context;
        private readonly IOrderRepository _orderRepository;

        public OrderDetailsRepository(EMarketContext context, IOrderRepository orderRepository)
        {
            _context = context;
            _orderRepository = orderRepository;
        }

        public Task<bool> Create(OrderDetail entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(OrderDetail entity)
        {
            throw new NotImplementedException();
        }

        public Task<OrderDetail?> GetById(int id)
        {
            throw new NotImplementedException();
        }



        public Task<IEnumerable<OrderDetail>> Select()
        {
            throw new NotImplementedException();
        }

        public Task<OrderDetail> Update(OrderDetail entity)
        {
            throw new NotImplementedException();
        }
    }
}
