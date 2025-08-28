using Ecommerse.Db.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.Db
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
