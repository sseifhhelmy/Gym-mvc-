using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_mvc_.Repositoires.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private GymDBContext _DbContext;

        public PlanRepository(GymDBContext dbContext)
        {
            _DbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _DbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _DbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _DbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
