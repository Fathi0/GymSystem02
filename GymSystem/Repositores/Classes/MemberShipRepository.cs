using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predcite = null, CancellationToken ct = default)
        {
            return  predcite is null?
                await _dbContext.MemberShips.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct)
                : await _dbContext.MemberShips.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).Where(predcite).ToListAsync(ct);
        }
    }
}
