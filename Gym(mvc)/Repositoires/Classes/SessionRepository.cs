using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_mvc_.Repositoires.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDBContext dbContext) : base(dbContext) { }

        public Task<List<Session>> GetAllWithTrainerAsync(CancellationToken ct = default) =>
            _set.AsNoTracking().Include(s => s.Trainer).OrderBy(s => s.StartDate).ToListAsync(ct);

        public Task<Session?> GetWithTrainerAsync(int id, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Session> query = tracking ? _set : _set.AsNoTracking();
            return query.Include(s => s.Trainer).FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        public Task<bool> HasTrainerOverlapAsync(int trainerId, DateTime startDate, DateTime endDate, int? excludedSessionId = null, CancellationToken ct = default) =>
            _set.AnyAsync(s => s.TrainerId == trainerId &&
                (!excludedSessionId.HasValue || s.Id != excludedSessionId.Value) &&
                s.StartDate < endDate && s.EndDate > startDate, ct);
    }
}
