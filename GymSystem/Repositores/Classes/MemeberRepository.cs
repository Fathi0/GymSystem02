using GymSystem.Contexts;
using GymSystem.Entites;
using GymSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositores.Classes
{
    public class MemeberRepository :GenericRepository<Member>, IMemeberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemeberRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }


    }
}
