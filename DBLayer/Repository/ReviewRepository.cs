using DBLayer.Entities;
using DBLayer.Interfaces;

namespace DBLayer.Repository
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly EMarketContext _context;

        public ReviewRepository(EMarketContext context)
        {
            _context = context;
        }
        public async Task<bool> Create(Review entity)
        {
            await _context.AddAsync(entity);
            return await _context.SaveChangesAsync() > 0;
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
