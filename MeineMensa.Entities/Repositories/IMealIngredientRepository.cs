using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IMealIngredientRepository : IGenericRepository<MealIngredient>
    {
        // Get all ingredients for a specific meal with inventory details
        IEnumerable<MealIngredient> GetIngredientsByMealId(int mealId);

        // Get a single ingredient with related Meal and Inventory
        MealIngredient GetWithDetails(int id);
    }
}
