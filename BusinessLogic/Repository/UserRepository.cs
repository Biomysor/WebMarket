using AutoMapper;
using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;

namespace BusinessLogic.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DBLayer.Interfaces.IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserRepository(IMapper mapper, DBLayer.Interfaces.IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }
        public async Task<bool> Create(User entity)
        {
            var mapEntity = _mapper.Map<DBLayer.Entities.User>(entity);
            return await _userRepository.Create(mapEntity);
        }

        public Task<bool> Delete(User entity)
        {
            throw new NotImplementedException();
        }

        public async Task<User> GetById(int id)
        {
            var dbUser = await _userRepository.GetById(id);
            return _mapper.Map<User>(dbUser);
        }
        public async Task<User> GetByEmail(string email)
        {
            var dbUser = await _userRepository.GetByEmail(email);
            return _mapper.Map<User>(dbUser);
        }
        public Task<IEnumerable<User>> Select()
        {
            throw new NotImplementedException();
        }

        public async Task<User> Update(User entity)
        {
            var mapEntity = _mapper.Map<DBLayer.Entities.User>(entity);
            var dbUser = await _userRepository.Update(mapEntity);
            return _mapper.Map<User>(dbUser);
        }
    }
}
