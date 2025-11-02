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
    public class InventoryUsageRepository : GenericRepository<InventoryUsage>, IInventoryUsageRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryUsageRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Get all usage records with Inventory details
        public IEnumerable<InventoryUsage> GetUsagesWithDetails()
        {
            return _context.InventoryUsages
                           .Include(u => u.Inventory)
                           .OrderByDescending(u => u.UsageDate)
                           .ToList();
        }

        // Calculate usages for both meals and drinks
        public void CalculateAllUsages()
        {
            // ====== 1. Meals ======
            var activePlans = _context.MenuPlans
                .Include(p => p.Meal)
                    .ThenInclude(m => m.MealIngredients)
                        .ThenInclude(mi => mi.Inventory)
                .Where(p => p.IsActive)
                .ToList();

            foreach (var plan in activePlans)
            {
                var meal = plan.Meal;
                if (meal == null || meal.AvailableQuantity <= 0)
                    continue;

                foreach (var ingredient in meal.MealIngredients)
                {
                    // Calculate total usage per ingredient
                    var totalUsed = meal.AvailableQuantity * ingredient.QuantityRequired;

                    // Check if already exists for this date to avoid duplicates
                    bool exists = _context.InventoryUsages.Any(u =>
                        u.InventoryId == ingredient.InventoryId &&
                        u.UsageDate.Date == plan.Date.Date);

                    if (exists)
                        continue;

                    var usage = new InventoryUsage
                    {
                        InventoryId = ingredient.InventoryId,
                        QuantityUsed = totalUsed,
                        UsageDate = plan.Date
                    };

                    _context.InventoryUsages.Add(usage);
                }
            }

            // ====== 2. Drinks ======
            var drinks = _context.Drinks.ToList();
            var inventories = _context.Inventories.ToList();

            foreach (var drink in drinks)
            {
                // Match inventory by name
                var inventory = inventories.FirstOrDefault(i => i.Name == drink.Name);
                if (inventory == null)
                    continue;

                // Total purchased quantity
                var totalPurchased = _context.InventoryPurchases
                    .Where(p => p.InventoryId == inventory.Id)
                    .Sum(p => p.QuantityAdded);

                // Quantity sold = purchased - available
                var soldQuantity = totalPurchased - drink.AvailableQuantity;
                if (soldQuantity <= 0)
                    continue;

                // Check if already exists for today to avoid duplicates
                bool exists = _context.InventoryUsages.Any(u =>
                    u.InventoryId == inventory.Id &&
                    u.UsageDate.Date == DateTime.Today);

                if (exists)
                    continue;

                var usage = new InventoryUsage
                {
                    InventoryId = inventory.Id,
                    QuantityUsed = soldQuantity,
                    UsageDate = DateTime.Today
                };

                _context.InventoryUsages.Add(usage);
            }

            _context.SaveChanges();
        }
    }
}
