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

        public async Task<Plan?> GetbyIdAsync(int id, CancellationToken ct = default)
        {
           return await _dbContext.Plans.FindAsync(id, ct);
        }

        public  async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }

        }
    }
}
