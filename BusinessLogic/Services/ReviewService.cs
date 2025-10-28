using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;
using BusinessLogic.Interfaces.Services;

namespace BusinessLogic.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }
        public async Task<bool> AddReviewAsync(Review review)
        {
            return await _reviewRepository.Create(review);
        }
    }
}
