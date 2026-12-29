
using System.Linq.Expressions;

namespace HotelManagement.API.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task<T?> GetByIdWithIncludeAsync(
            int id,
            Expression<Func<T, object>> include);

        Task<List<T>> GetPagedAsync(int pageNumber, int pageSize);

        Task<int> CountAsync();

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task SaveAsync();
    }
}
