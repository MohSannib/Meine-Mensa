using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IDrinkRepository : IGenericRepository<Drink>
    {
        Drink GetDrinkWithUsage(int id);
        IEnumerable<Drink> SearchDrinks(string? name, bool? isAvailable = null);
    }
}
