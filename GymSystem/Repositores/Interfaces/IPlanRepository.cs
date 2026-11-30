using GymSystem.Entites;

namespace GymSystem.Repositores.Interfaces
{
    public interface IPlanRepository
    {
      Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    }
}
