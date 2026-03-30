using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Linq.Expressions;

namespace Repositories
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly RepositoryContext context;

        public RepositoryBase(RepositoryContext context)
        {
            this.context = context;
        }

        public void Create(T entity)
        {
           context.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            context.Set<T>().Remove(entity);
        }

        public IQueryable<T> FindAll(bool trackChanges)
        {
            return trackChanges
                ? context.Set<T>()
                : context.Set<T>().AsNoTracking();
        }

        public T? FindByCondition( Expression<Func<T,bool>> expression, bool trackChanges)
        {
            return trackChanges
                ? context.Set<T>().Where(expression).SingleOrDefault()
                : context.Set<T>().Where(expression).AsNoTracking().SingleOrDefault();
                
        }

        public void Update(T entity)
        {
            context.Set<T>().Update(entity);
        }
    }
}
