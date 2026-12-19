using AutoMapper;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Trainers;

namespace Gym_mvc_.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default) =>
            _mapper.Map<IEnumerable<TrainerViewModel>>(await _trainerRepository.GetAllAsync(ct));

        public async Task<TrainerViewModel?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<string?> CreateAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return "A trainer with the same email already exists.";
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return "A trainer with the same phone number already exists.";

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Today;
            return await _trainerRepository.AddAsync(trainer, ct) > 0 ? null : "The trainer could not be created.";
        }

        public async Task<TrainerToUpdateViewModel?> GetToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<string?> UpdateAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return "Trainer not found.";
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct))
                return "A trainer with the same email already exists.";
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct))
                return "A trainer with the same phone number already exists.";

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;
            return await _trainerRepository.UpdateAsync(ct) > 0 ? null : "No changes were saved.";
        }

        public async Task<string?> DeleteAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetWithSessionsAsync(id, tracking: true, ct);
            if (trainer is null) return "Trainer not found.";
            if (trainer.Sessions.Count > 0) return "This trainer cannot be deleted because sessions are associated with them.";
            return await _trainerRepository.DeleteAsync(trainer, ct) > 0 ? null : "The trainer could not be deleted.";
        }
    }
}
