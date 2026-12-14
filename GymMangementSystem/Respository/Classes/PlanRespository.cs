using GymMangementSystem.Contexts;
using GymMangementSystem.Entities;
using GymMangementSystem.Respository.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Respository.Classes
{
    public class PlanRespository : IPlanRespository
    {
        private GymDbContext _dbContext;
        public PlanRespository(GymDbContext dbContext)
        {
            _dbContext= dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

        }
    }
}
