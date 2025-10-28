using AutoMapper;
using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;

namespace BusinessLogic.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DBLayer.Interfaces.IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public OrderRepository(DBLayer.Interfaces.IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateAsync(Order order, List<OrderDetail> details)
        {
            var mapOrder = _mapper.Map<DBLayer.Entities.Order>(order);
            var mapDetails = _mapper.Map<List<DBLayer.Entities.OrderDetail>>(details);

            return await _orderRepository.CreateAsync(mapOrder, mapDetails);
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId)
        {
            var orders = await _orderRepository.GetUserOrdersAsync(userId);
            return _mapper.Map<IEnumerable<Order>>(orders);
        }

        public Task<bool> Create(Order entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(Order entity)
        {
            throw new NotImplementedException();
        }

        public Task<Order> GetById(int id)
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
