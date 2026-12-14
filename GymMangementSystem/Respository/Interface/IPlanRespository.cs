using GymMangementSystem.Entities;

namespace GymMangementSystem.Respository.Interface
{
    public interface IPlanRespository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    }
}
