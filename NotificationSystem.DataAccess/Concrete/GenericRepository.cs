using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NotificationSystem.DataAccess.Abstract;
using NotificationSystem.Entities.Abstract;

namespace NotificationSystem.DataAccess.Concrete
{
    public class GenericRepository<TEntity, TContext> : IGenericRepository<TEntity>
    where TEntity:class,IEntity
    where TContext:DbContext
    {
        protected readonly TContext _context;

        public GenericRepository(TContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
           var values=await _context.Set<TEntity>().ToListAsync();
           return values;
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }

        public IQueryable<TEntity> GetByQueryAsync(Expression<Func<TEntity, bool>> predicate)
        {
            var query=_context.Set<TEntity>().Where(predicate);
            return query;
        }

        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
        }
    }
}