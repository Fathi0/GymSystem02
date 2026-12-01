using GymSystem.Entites;

namespace GymSystem.Repositores.Interfaces
{
    public interface IPlanRepository
    {
      Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan> GetByIdAsync(int id,CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
