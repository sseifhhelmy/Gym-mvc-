


using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_mvc_.Repositoires.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDBContext _dbContext;
        public MembershipRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }
       public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }

        
    }
}
