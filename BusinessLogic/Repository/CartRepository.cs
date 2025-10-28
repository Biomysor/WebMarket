using AutoMapper;
using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;

namespace BusinessLogic.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly DBLayer.Interfaces.ICartRepository _cartRepository;
        private readonly IMapper _mapper;

        public CartRepository(IMapper mapper, DBLayer.Interfaces.ICartRepository cartRepository)
        {
            _mapper = mapper;
            _cartRepository = cartRepository;
        }

        public async Task ClearCartAsync(int userId)
        {
            await _cartRepository.ClearCartAsync(userId);
        }

        public async Task<bool> Create(ShoppingCart entity)
        {
            var mapEntity = _mapper.Map<DBLayer.Entities.ShoppingCart>(entity);
            return await _cartRepository.Create(mapEntity);
        }

        public Task<bool> Delete(ShoppingCart entity)
        {
            throw new NotImplementedException();
        }

        public Task<ShoppingCart?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ShoppingCart>> Select()
        {
            var entities = await _cartRepository.Select();
            return _mapper.Map<IEnumerable<BusinessLogic.Entities.ShoppingCart>>(entities);
        }
        public async Task<IEnumerable<ShoppingCart>> SelectByUserId(int userId)
        {
            var entities = await _cartRepository.SelectByUserId(userId);
            return _mapper.Map<IEnumerable<BusinessLogic.Entities.ShoppingCart>>(entities);
        }

        public Task<ShoppingCart> Update(ShoppingCart entity)
        {
            throw new NotImplementedException();
        }
    }
}
