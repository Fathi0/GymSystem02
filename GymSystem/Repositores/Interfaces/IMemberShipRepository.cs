using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Interfaces
{
    public interface IMemberShipRepository : IGenaricRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMemberShipWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predcite = null, CancellationToken ct = default);
    }
}
