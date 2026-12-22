using Assigment_2Mvc.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assigment_2Mvc.Controllers
{
    public class PlanController: Controller
    {
        private readonly GymDbcontext _dbcontext = new GymDbcontext();
        public async Task<IActionResult> Index()
        {
            var plans = await _dbcontext._Plan.ToListAsync();
            return View(plans);

        }
    }
}
