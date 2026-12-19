


using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_mvc_.Repositoires.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {

        public MembershipRepository(GymDBContext dbContext):base(dbContext)
        {

        }

        public async Task<List<Membership>> GetAllMemberShipWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan);

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(m => m .StartDate).ToListAsync(ct);
        }

        public Task<Membership?> GetLatestForMemberAsync(int memberId, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Membership> query = tracking ? _set : _set.AsNoTracking();
            return query.Where(m => m.MemberId == memberId)
                .OrderByDescending(m => m.EndDate)
                .FirstOrDefaultAsync(ct);
        }
    }
}
