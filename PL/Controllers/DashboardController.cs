using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PL.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ITaskServices _taskServices;

        public DashboardController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var stats = await _taskServices.GetDashboardData(userId);
            return View(stats);
        }
    }
}
