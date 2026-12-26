using GymMangementSystem.Entities;

namespace GymMangementSystem.Respository.Interface
{
    public interface IMemberRepository
    {
      Task<IEnumerable<Member>>  GetAllAsync(CancellationToken ct=default);
      Task<Member?>  GetByIdAsync(int id, CancellationToken ct = default);
    }
}
