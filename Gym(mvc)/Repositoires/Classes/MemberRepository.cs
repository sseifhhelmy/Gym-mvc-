using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using AutoMapper.Execution;

namespace Gym_mvc_.Repositoires.Classes
{
    public class MemberRepository : GenericRepository<Members>, IMemberRepository
    {
        

        public MemberRepository(GymDBContext dbContext): base(dbContext)
        {
            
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
