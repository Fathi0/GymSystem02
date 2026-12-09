using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Interfaces
{
    public interface IGenaricRepository<TEntity> where TEntity : BaseEntity<int>
    {
        Task<IEnumerable<TEntity>> GetAllAsyns(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<TEntity?> FirstOrDefultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default);
    }
}
