using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositores.Classes
{
    public class MemeberRepository : IMemeberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemeberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsyns(CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.FindAsync(id, ct);
        }
    }
}
