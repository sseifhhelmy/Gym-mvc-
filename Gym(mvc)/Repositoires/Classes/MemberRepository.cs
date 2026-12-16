using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Gym_mvc_.Repositoires.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDBContext _dbContext;

        public MemberRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Members?> FirstOrDefaultAsync(
            Expression<Func<Members, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default)
        {
            IQueryable<Members> query = tracking
                ? _dbContext.Members
                : _dbContext.Members.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Members>> GetAllAsync(
            CancellationToken ct = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Members?> GetMemberWithCurrentOrUpcomingMembershipAsync(
    int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .Include(m => m.Memberships
                    .Where(mp => mp.EndDate > now)
                    .OrderBy(mp => mp.StartDate)
                    .Take(1))
                .ThenInclude(mp => mp.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }
    }
}
