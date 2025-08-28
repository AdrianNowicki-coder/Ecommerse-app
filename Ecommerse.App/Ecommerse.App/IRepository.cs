using Ecommerse.App.Entities;

namespace Ecommerse.App
{
    public interface IRepository<T> where T:BaseEnitity
    {
        Task Add(T entity);
        Task AddRange(IEnumerable<T> entities);
        Task Update(T entity);
        Task Delete(T entity);
        IQueryable<T> GetQueryable();
        Task<T> GetById(Guid Id);
    }
}
