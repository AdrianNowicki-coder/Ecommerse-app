using Ecommerse.Db.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.Db.Repositories
{
    public abstract class BaseRepository<T> : IRepository<T> where T : BaseEnitity
    {
        private EcommerseContext _context;
        public BaseRepository(EcommerseContext context)
        {
            this._context = context;
        }
        public async Task Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task AddRange(IEnumerable<T> entities)
        {
            foreach (var item in entities)
            {
                await _context.Set<T>().AddAsync(item);
            }
            await _context.SaveChangesAsync();
        }

        public async Task Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }

        public Task<T> GetById(Guid Id)
        {
            return _context.Set<T>().FirstAsync(x=> x.Id == Id);
        }

        public IQueryable<T> GetQueryable()
        {
            return _context.Set<T>().AsQueryable();
        }

        public async Task Update(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
