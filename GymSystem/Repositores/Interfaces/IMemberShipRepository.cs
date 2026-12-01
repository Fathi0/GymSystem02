using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate,CancellationToken ct = default);
    }
}
