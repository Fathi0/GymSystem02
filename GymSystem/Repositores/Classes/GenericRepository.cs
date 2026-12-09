using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Classes
{
    public class GenericRepository<TEntity> : IGenaricRepository<TEntity> where TEntity : BaseEntity<int>
    {
        private readonly GymDbContext _dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsyns(CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id, ct);
        }


        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AnyAsync(predicate, ct);
        }

        public async Task<TEntity?> FirstOrDefultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return tracking ?
                await _dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, ct)
                : await _dbContext.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
