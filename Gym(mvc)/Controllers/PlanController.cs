using Microsoft.AspNetCore.Mvc;
using Gym_mvc_.ViewModels.Plans;
using Gym_mvc_.Services.Interfaces;


namespace Gym_mvc_.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
       

        // DI
        public PlanController( IPlanService planService)
        {
            _planService = planService;
        }

        // Index
        public async Task<IActionResult> Index()
        {
            var planViewModels = await _planService.GetAllAsync();

            return View(planViewModels);
        }

        // Edit GET
        [HttpGet]
        public async Task<IActionResult> Edit(
            int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(id, ct);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Edited.";
                return RedirectToAction(nameof(Index));
            }

            

            return View(plan);
        }

        // Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
    [FromRoute] int id,
    UpdatePlanViewModel UpdatedPlan,
    CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(UpdatedPlan);

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update plan.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(
    [FromRoute] int id, CancellationToken ct)
        {
            var result = await _planService.ToggleStatusAsync(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Cannot change plan status.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan status updated successfully.";

            return RedirectToAction(nameof(Index));
        }

    }
}