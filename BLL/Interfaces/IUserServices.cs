using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IUserServices
    {
        Task<IEnumerable<ApplicationUser>> GetAllUser();
        Task<bool> ToggleUserStatus(string userId);
        Task<bool> DeleteUser(string userId);
    }
}
