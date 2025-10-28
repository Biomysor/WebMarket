using AutoMapper;
using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;

namespace BusinessLogic.Repository
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly DBLayer.Interfaces.IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;

        public ReviewRepository(IMapper mapper, DBLayer.Interfaces.IReviewRepository reviewRepository)
        {
            _mapper = mapper;
            _reviewRepository = reviewRepository;
        }
        public async Task<bool> Create(Review entity)
        {
            var mapEntity = _mapper.Map<DBLayer.Entities.Review>(entity);
            return await _reviewRepository.Create(mapEntity);
        }

        public Task<bool> Delete(Review entity)
        {
            throw new NotImplementedException();
        }

        public Task<Review?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Review>> Select()
        {
            throw new NotImplementedException();
        }

        public Task<Review> Update(Review entity)
        {
            throw new NotImplementedException();
        }
    }
}
