using Gym_mvc_.Contexts;
using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Repositoires.Classes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gym_mvc_.Entities;

namespace Gym_mvc_.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        // DI
        public PlanController(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        // Index
        public async Task<IActionResult> Index()
        {
            var Plans = await _planRepository.GetAllAsync();

            return View(Plans);
        }

        // Edit GET
        [HttpGet]
        public async Task<IActionResult> Edit(
            int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Edited.";
                return RedirectToAction(nameof(Index));
            }

            var hascurrentMembershipAsync =
                await _membershipRepository.AnyAsync(
                    m => m.PlanId == id &&
                    m.EndDate > DateTime.Now, ct);

            if (hascurrentMembershipAsync)
            {
                TempData["ErrorMessage"] =
                    "Cannot edit plan with current memberships.";

                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        // Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(
            [FromRoute] int id,
            Plan UpdatedPlan,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(UpdatedPlan);

            var plan = await _planRepository.GetPlanByIdAsync(id);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Edited.";
                return RedirectToAction(nameof(Index));
            }

            var hascurrentMembershipAsync =
                await _membershipRepository.AnyAsync(
                    m => m.PlanId == id &&
                    m.EndDate > DateTime.Now, ct);

            if (hascurrentMembershipAsync)
            {
                TempData["ErrorMessage"] =
                    "Cannot edit plan with current memberships.";

                return RedirectToAction(nameof(Index));
            }

            plan.DurationInDays = UpdatedPlan.DurationInDays;
            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;

            var result = await _planRepository.UpdateAsync(ct);

            if (result == 0)
            {
                TempData["ErrorMessage"] = "Failed to update plan.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Activate & Deactivate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(
            int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            if (plan.IsActive)
            {
                var hascurrentMembershipAsync =
                    await _membershipRepository.AnyAsync(
                        m => m.PlanId == id &&
                        m.EndDate > DateTime.Now, ct);

                if (hascurrentMembershipAsync)
                {
                    TempData["ErrorMessage"] =
                        "Cannot deactivate plan with current memberships.";

                    return RedirectToAction(nameof(Index));
                }
            }

            plan.IsActive = !plan.IsActive;

            var result = await _planRepository.UpdateAsync(ct);

            if (result == 0)
            {
                TempData["ErrorMessage"] = "Failed to update plan status.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = plan.IsActive
                ? "Plan activated successfully."
                : "Plan deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}