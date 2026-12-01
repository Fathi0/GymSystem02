using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositores.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
           return await _dbContext.plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan> GetByIdAsync(int id, CancellationToken ct = default)
        {
           return await _dbContext.plans.FindAsync(id, ct);
        }
    }
}
