using Gym_mvc_.ViewModels.Plans;

namespace Gym_mvc_.Services.Interfaces
{
    public interface IPlanService
    {

        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id  , UpdatePlanViewModel model , CancellationToken ct = default);

        Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);

    }
}
