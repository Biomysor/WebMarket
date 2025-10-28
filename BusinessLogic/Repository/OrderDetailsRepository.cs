using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;

namespace BusinessLogic.Repository
{
    public class OrderDetailsRepository : IOrderDetailsRepository
    {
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
