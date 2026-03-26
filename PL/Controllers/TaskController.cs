using BLL.Interfaces;
using DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PL.Controllers
{
    [Authorize]
    public class TaskController : Controller
    {
        private readonly ITaskServices _taskServices;

        public TaskController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }
        //public async Task<IActionResult> Index()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var tasks = await _taskServices.GetAllTasks(userId);
        //    return View(tasks);
        //}
        public async Task<IActionResult> Index(string searchTitle, string priority, string status)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // بنبعت كل بارامترات البحث للـ Service
            var tasks = await _taskServices.GetAllTasks(userId, searchTitle, priority, status);

            return View(tasks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            task.UserId = userId;
            task.CreatedAt = DateTime.Now;

            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                await _taskServices.CreateTask(task);
                return RedirectToAction("Index");
            }
            return View(task);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskServices.GetTaskById(id);
            if (task == null) return NotFound();

            return View(task);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TaskItem task)
        {
            task.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                await _taskServices.UpdateTask(task);
                return RedirectToAction("Index");
            }
            return View(task);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _taskServices.DeleteTask(id);
            return RedirectToAction("Index");
        }

    }
}
