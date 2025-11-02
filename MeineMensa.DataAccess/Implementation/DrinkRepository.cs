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
    public class DrinkRepository : GenericRepository<Drink>, IDrinkRepository
    {
        private readonly ApplicationDbContext _context;

        public DrinkRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public Drink GetDrinkWithUsage(int id)
        {
            return _context.Drinks
                           .Include(d => d.InventoryUsages)
                           .SingleOrDefault(d => d.Id == id);
        }

        public IEnumerable<Drink> SearchDrinks(string? name, bool? isAvailable = null)
        {
            IQueryable<Drink> query = _context.Drinks;

            if (!string.IsNullOrEmpty(name))
                query = query.Where(d => d.Name.Contains(name));

            if (isAvailable.HasValue)
                query = query.Where(d => d.IsAvailable == isAvailable.Value);

            return query.ToList();
        }
    }
}
