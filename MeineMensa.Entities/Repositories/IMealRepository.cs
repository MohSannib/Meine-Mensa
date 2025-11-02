using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IMealRepository : IGenericRepository<Meal>
    {
        Meal GetMealWithIngredients(int id);
        IEnumerable<Meal> SearchMeals(string? name, bool? isAvailable = null);
    }
}
