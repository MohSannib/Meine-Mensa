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
    public class MealRepository : GenericRepository<Meal>, IMealRepository
    {
        private readonly ApplicationDbContext _context;
        public MealRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public Meal GetMealWithIngredients(int id)
        {
            return _context.Meals
                           .Include(m => m.MealIngredients)
                           .ThenInclude(mi => mi.Inventory)
                           .SingleOrDefault(m => m.Id == id);
        }

        public IEnumerable<Meal> SearchMeals(string? name, bool? isAvailable = null)
        {
            IQueryable<Meal> query = _context.Meals;

            if (!string.IsNullOrEmpty(name))
                query = query.Where(m => m.Name.Contains(name));

            if (isAvailable.HasValue)
                query = query.Where(m => m.IsAvailable == isAvailable.Value);

            return query.ToList();
        }
    }
}
