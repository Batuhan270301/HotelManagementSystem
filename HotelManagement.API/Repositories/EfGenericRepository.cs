
using HotelManagement.API.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace HotelManagement.API.Repositories
{
    public class EfGenericRepository<T> : IGenericRepository<T>
        where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public EfGenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        // İlişkili kayıtları da getirir
        public async Task<T?> GetByIdWithIncludeAsync(
            int id,
            Expression<Func<T, object>> include)
        {
            return await _dbSet
                .Include(include)
                .FirstOrDefaultAsync(x =>
                    EF.Property<int>(x, "Id") == id);
        }

        // Sayfalama işlemi
        public async Task<List<T>> GetPagedAsync(
            int pageNumber, int pageSize)
        {
            return await _dbSet
                .OrderBy(x => EF.Property<int>(x, "Id"))
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Toplam kayıt sayısı
        public async Task<int> CountAsync()
        {
            return await _dbSet.CountAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
