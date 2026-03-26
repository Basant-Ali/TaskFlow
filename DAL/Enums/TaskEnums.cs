using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enums
{
    public enum TaskEnums
    {
        Pending,
        InProgress,
        Completed,
        Cancelled
    }

    public enum Priority
    {
        Low,
        Medium,
        High
    }
}
