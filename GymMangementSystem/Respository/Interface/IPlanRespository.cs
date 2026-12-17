using GymMangementSystem.Entities;

namespace GymMangementSystem.Respository.Interface
{
    public interface IPlanRespository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task <Plan?> GetbyIdAsync(int  id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
