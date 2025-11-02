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
    public class MealIngredientRepository : GenericRepository<MealIngredient>, IMealIngredientRepository
    {
        private readonly ApplicationDbContext _context;

        public MealIngredientRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Get all ingredients for a specific meal with related Inventory
        public IEnumerable<MealIngredient> GetIngredientsByMealId(int mealId)
        {
            return _context.MealIngredients
                .Include(mi => mi.Inventory)
                .Where(mi => mi.MealId == mealId)
                .ToList();
        }

        // Get one MealIngredient with full details (Meal + Inventory)
        public MealIngredient GetWithDetails(int id)
        {
            return _context.MealIngredients
                .Include(mi => mi.Meal)
                .Include(mi => mi.Inventory)
                .SingleOrDefault(mi => mi.Id == id);
        }
    }
}
