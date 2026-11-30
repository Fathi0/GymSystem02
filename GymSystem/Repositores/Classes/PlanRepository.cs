using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositores.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext = new GymDbContext();
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
           return await dbContext.plans.AsNoTracking().ToListAsync(ct);
        }
    }
}
