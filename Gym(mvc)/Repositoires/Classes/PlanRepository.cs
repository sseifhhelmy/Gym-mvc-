using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace Gym_mvc_.Repositoires.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        private GymDBContext _DbContext;

        public PlanRepository(GymDBContext dbContext) : base(dbContext)
        {
            _DbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(
    Expression<Func<Plan, bool>>? predicate = null,
    CancellationToken ct = default)
        {
            IQueryable<Plan> query = _set.AsNoTracking();

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }


        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _DbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

    }
}
