using Gym_mvc_.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_mvc_.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }


        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
    }
}
