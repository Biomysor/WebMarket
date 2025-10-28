using BusinessLogic.Entities;

namespace BusinessLogic.Interfaces.Services
{
    public interface IReviewService
    {
        Task<bool> AddReviewAsync(Review review);
    }
}
