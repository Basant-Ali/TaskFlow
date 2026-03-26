using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PL.Models;

namespace PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserServices _userServices;
        private readonly ITaskServices _taskServices;

        public UserController(IUserServices userServices, ITaskServices taskServices)
        {
            _userServices = userServices;
            _taskServices = taskServices;
        }
        
        public async Task<IActionResult> Index()
        {
            var allUsers = await _userServices.GetAllUser();
            var userViewModels = new List<UserViewModel>();

            foreach (var user in allUsers)
            {
                var userTasks = await _taskServices.GetAllTasks(user.Id, null, null, null);

                userViewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    TotalTasksCount = userTasks.Count()
                });
            }
            return View(userViewModels);
        }

        public async Task<IActionResult> ToggleStatus(string id)
        {
            var result = await _userServices.ToggleUserStatus(id);
            if (result)
            {
                return RedirectToAction("Index");
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _userServices.DeleteUser(id); 

            if (result)
            {
                return RedirectToAction(nameof(Index));
            }

            return NotFound();
        }
    }
}
