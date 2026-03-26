using BLL.DTOs;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class TaskServices : ITaskServices
    {
        private readonly IUnitOfWork _unitOfWork;
        
        public TaskServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardDTO> GetDashboardData(string userId)
        {
            var allTasks = await _unitOfWork.Tasks.GetAll();
            var userTasks = allTasks.Where(t => t.UserId == userId).ToList();

            var dto = new DashboardDTO
            {
                TotalTasks = userTasks.Count,
                CompletedTasks = userTasks.Count(t => t.Status == DAL.Enums.TaskEnums.Completed),
                PendingTasks = userTasks.Count(t => t.Status == DAL.Enums.TaskEnums.Pending),
            };

            dto.CompletionPercentage = dto.TotalTasks > 0
                ? (double)dto.CompletedTasks / dto.TotalTasks * 100 : 0;

            return dto;
        }

        public async Task CreateTask(TaskItem task)
        {
            await _unitOfWork.Tasks.Add(task);
            await _unitOfWork.Complete();
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasks(string userId, string searchTitle, string priority, string status)
        {
            var allTasks = await _unitOfWork.Tasks.GetAll(); 
            var query = allTasks.AsQueryable().Where(t => t.UserId == userId);

            if (!string.IsNullOrEmpty(searchTitle))
            {
                query = query.Where(t => t.Title.Contains(searchTitle));
            }

            if (!string.IsNullOrEmpty(priority))
            {
                query = query.Where(t => t.Priority.ToString() == priority);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(t => t.Status.ToString() == status);
            }

            return query.ToList();
        }

        public async Task<TaskItem> GetTaskById(int id)
        {
            return await _unitOfWork.Tasks.GetById(id);
        }

        public async Task UpdateTask(TaskItem task)
        {
            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.Complete();
        }

        public async Task DeleteTask(int id)
        {
            var task = await _unitOfWork.Tasks.GetById(id);
            if (task != null)
            {
                _unitOfWork.Tasks.Delete(task);
                await _unitOfWork.Complete();
            }
        }
    }
}
