using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Classes
{
    public class MemeberRepository : IMemeberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemeberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            _dbContext.Members.Add(entity);
            return SaveAsync(ct);

        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<Member?> FirstOrDefultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return   tracking ? 
                await _dbContext.Members.FirstOrDefaultAsync(predicate, ct) 
                : await _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsyns(CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking().ToListAsync(ct);

        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.FindAsync(id, ct);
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
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
