using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_mvc_.Repositoires.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDBContext dbContext) : base(dbContext) { }

        public Task<Trainer?> GetWithSessionsAsync(int id, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Trainer> query = tracking ? _set : _set.AsNoTracking();
            return query.Include(t => t.Sessions).FirstOrDefaultAsync(t => t.Id == id, ct);
        }
    }
}
