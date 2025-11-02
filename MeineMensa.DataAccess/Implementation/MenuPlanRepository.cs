using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Implementation
{
    public class MenuPlanRepository : GenericRepository<MenuPlan>, IMenuPlanRepository
    {
        private readonly ApplicationDbContext _context;

        public MenuPlanRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Get all menu plans for a given week
        public IEnumerable<MenuPlan> GetMenuPlansForWeek(DateTime weekStart)
        {
            DateTime weekEnd = weekStart.AddDays(7);

            return _context.MenuPlans
                           .Include(mp => mp.Meal) // include Meal details
                           .Where(mp => mp.Date >= weekStart && mp.Date < weekEnd)
                           .OrderBy(mp => mp.Date)
                           .ThenBy(mp => mp.MealType) // optional if you have MealType
                           .ToList();
        }
    }
}
