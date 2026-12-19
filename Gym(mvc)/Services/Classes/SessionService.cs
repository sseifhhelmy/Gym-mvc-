using AutoMapper;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Sessions;

namespace Gym_mvc_.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, IGenericRepository<Trainer> trainerRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllAsync(CancellationToken ct = default) =>
            _mapper.Map<IEnumerable<SessionViewModel>>(await _sessionRepository.GetAllWithTrainerAsync(ct));

        public async Task<SessionViewModel?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetWithTrainerAsync(id, ct: ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersAsync(CancellationToken ct = default) =>
            _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(await _trainerRepository.GetAllAsync(ct));

        public async Task<string?> CreateAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var error = await ValidateAsync(model, null, ct);
            if (error is not null) return error;
            return await _sessionRepository.AddAsync(_mapper.Map<Session>(model), ct) > 0 ? null : "The session could not be created.";
        }

        public async Task<UpdateSessionViewModel?> GetToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, ct: ct);
            return session is null || session.StartDate <= DateTime.Now ? null : _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<string?> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
            if (session is null) return "Session not found.";
            if (session.StartDate <= DateTime.Now) return "Only upcoming sessions can be edited.";
            var error = await ValidateAsync(model, id, ct);
            if (error is not null) return error;
            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;
            return await _sessionRepository.UpdateAsync(ct) > 0 ? null : "The session could not be updated.";
        }

        public async Task<string?> DeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
            if (session is null) return "Session not found.";
            if (session.StartDate <= DateTime.Now) return "Only upcoming sessions can be deleted.";
            return await _sessionRepository.DeleteAsync(session, ct) > 0 ? null : "The session could not be deleted.";
        }

        private async Task<string?> ValidateAsync(CreateSessionViewModel model, int? excludedId, CancellationToken ct)
        {
            if (model.StartDate <= DateTime.Now) return "The session must start in the future.";
            if (model.EndDate <= model.StartDate) return "End date must be later than start date.";
            if (model.Capacity is < 1 or > 25) return "Capacity must be between 1 and 25.";
            if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct)) return "The selected trainer does not exist.";
            if (await _sessionRepository.HasTrainerOverlapAsync(model.TrainerId, model.StartDate, model.EndDate, excludedId, ct))
                return "The trainer already has another session during this time.";
            return null;
        }
    }
}
