using GymSystem.Entites;

namespace GymSystem.Repositores.Interfaces
{
    public interface IMemeberRepository
    {
       Task<IEnumerable<Member>> GetAllAsyns(CancellationToken ct = default);
       Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
