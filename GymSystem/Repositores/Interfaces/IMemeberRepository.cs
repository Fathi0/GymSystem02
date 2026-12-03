using GymSystem.Entites;

namespace GymSystem.Repositores.Interfaces
{
    public interface IMemeberRepository
    {
       Task<IEnumerable<Member>> GetAllAsyns(CancellationToken ct = default);
    }
}
