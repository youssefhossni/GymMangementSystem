using GymMangementSystem.Contexts;
using GymMangementSystem.Entities;
using GymMangementSystem.Respository.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Respository.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
          return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
          return await _dbContext.Members.FindAsync(id, ct);
        }
    }
}
