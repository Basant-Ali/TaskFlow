using BLL.DTOs;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface ITaskServices
    {
        Task<DashboardDTO> GetDashboardData(string userId);
        Task<IEnumerable<TaskItem>> GetAllTasks(string userId, string searchTitle = null, string priority = null, string status = null);
        Task CreateTask(TaskItem task);
        Task UpdateTask(TaskItem task);
        Task DeleteTask(int id);
        Task<TaskItem> GetTaskById(int id);

    }
}
