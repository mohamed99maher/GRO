using System.Linq.Expressions;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IGenericRepo<T> where T : class
    {
        Task<IEnumerable<T>> GetAllGenericAsync
            (
            Expression<Func<T, bool>>? filter = null,
            bool trackChanges = false,
            string includeProperties = ""
            );
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        void Create(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string includeProperties = "", int pageNumber = 1, int pageSize = 10);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false);
    }
}