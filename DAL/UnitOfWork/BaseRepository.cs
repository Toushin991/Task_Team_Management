using DAL.Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DAL.UnitOfWork
{

    public interface IBaseRepository<T> where T : class
    {
        Task<T> GetById(long id);
        Task<List<T>> GetAll();
        System.Threading.Tasks.Task Add(T entity);
        void Delete(T entity);
        void Update(T entity);
        Task<T> FindFirstOrDefault(Expression<Func<T, bool>> expression);
        //Task<T> FindLastOrDefault(Expression<Func<T, bool>> expression);
        Task<T> FindLastOrDefault(Expression<Func<T, bool>> expression, Expression<Func<T, object>> orderBy);
        void Detach(T entity);
        Task<List<T>> FindByCondition(Expression<Func<T, bool>> expression);
        System.Threading.Tasks.Task AddRange(List<T> entity);
    }
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected Task_Team_ManagementContext _context;

        public BaseRepository(
            Task_Team_ManagementContext context)
        {
            _context = context;
        }
        public virtual async System.Threading.Tasks.Task Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }
        public virtual async System.Threading.Tasks.Task AddRange(List<T> entity)
        {
            await _context.Set<T>().AddRangeAsync(entity);
        }
        public virtual async Task<T> FindFirstOrDefault(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(expression);

        }
        public virtual async Task<T> FindLastOrDefault(Expression<Func<T, bool>> expression, Expression<Func<T, object>> orderBy)
        {
            return await _context.Set<T>()
                       .AsNoTracking()
                       .Where(expression)  // Filter based on the given condition
                       .OrderByDescending(orderBy)  // Order by the provided field
                       .FirstOrDefaultAsync();  // Fetch the first record in descending order

            //// Find the last entity where the condition matches and order by 'Id'
            //var result = await yourRepository.FindLastOrDefault(
            //    x => x.SomeProperty == someValue,
            //    x => x.Id  // Ordering by the 'Id' field
            //);
        }

        public virtual async Task<List<T>> FindByCondition(Expression<Func<T, bool>> expression)
        {

            return await _context.Set<T>().Where(expression).AsNoTracking().ToListAsync();

        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
        public void Detach(T entity)
        {
            _context.Entry(entity).State = EntityState.Detached;
        }
        public async Task<T> GetById(long id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<List<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
    }
}

