using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Plans;

namespace Gym_mvc_.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        // DI
        public PlanService(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        // Get All Plans
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(
            CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(null, ct);

            return plans.Select(plan => new PlanViewModel()
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationInDays = plan.DurationInDays,
                Price = plan.Price,
                IsActive = plan.IsActive

            }).OrderBy(p => p.DurationInDays).ToList();
        }

        // Get Plan For Edit
        public async Task<UpdatePlanViewModel?> GetPlanViewModelAsync(
            int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return null;

            if (await _membershipRepository.AnyAsync(
                m => m.PlanId == id &&
                m.EndDate > DateTime.Now, ct))
                return null;

            return new UpdatePlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationInDays = plan.DurationInDays,
                Price = plan.Price
            };
        }

        // Update Plan
        public async Task<bool> UpdatePlanAsync(
            int id,
            UpdatePlanViewModel model,
            CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return false;

            if (await _membershipRepository.AnyAsync(
                m => m.PlanId == id &&
                m.EndDate > DateTime.Now, ct))
                return false;

            plan.Name = model.Name;
            plan.DurationInDays = model.DurationInDays;
            plan.Price = model.Price;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        // Activate & Deactivate
        public async Task<bool> ToggleStatusAsync(
            int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null)
                return false;

            if (plan.IsActive)
            {
                var hasCurrentMembership =
                    await _membershipRepository.AnyAsync(
                        m => m.PlanId == id &&
                        m.EndDate > DateTime.Now, ct);

                if (hasCurrentMembership)
                    return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}