using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Interfaces
{
    public interface IMemeberRepository
    {
       Task<IEnumerable<Member>> GetAllAsyns(CancellationToken ct = default);
       Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default); 
        Task<Member?> FirstOrDefultAsync(Expression<Func<Member,bool>> predicate,bool tracking = false, CancellationToken ct = default);
    }
}
