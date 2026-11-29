using Gym_mvc_.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_mvc_.Controllers
{
    public class PlanController : Controller
    {

        private GymDBContext dBContext = new GymDBContext();
        public async Task<IActionResult> Index()
        {
            var Plans = await dBContext.Plans.ToListAsync();
            return View(Plans);
        }
    }
}
