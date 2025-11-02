using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IMenuPlanRepository : IGenericRepository<MenuPlan>
    {
        IEnumerable<MenuPlan> GetMenuPlansForWeek(DateTime weekStart);
    }
}
