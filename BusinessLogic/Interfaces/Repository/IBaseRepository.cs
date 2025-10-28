namespace BusinessLogic.Interfaces.Repository
{
    public interface IBaseRepository<T>
    {
        public Task<bool> Create(T entity);
        public Task<bool> Delete(T entity);
        public Task<T> Update(T entity);
        public Task<IEnumerable<T>> Select();
        public Task<T?> GetById(int id);
    }
}
