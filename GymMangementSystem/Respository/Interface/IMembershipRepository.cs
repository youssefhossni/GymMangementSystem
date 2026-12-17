using GymMangementSystem.Entities;
using System.Linq.Expressions;

namespace GymMangementSystem.Respository.Interface
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip,bool>> predicate,CancellationToken ct=default);

    }
}
