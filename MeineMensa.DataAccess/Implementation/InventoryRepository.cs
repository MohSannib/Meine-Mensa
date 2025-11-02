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
    public class InventoryRepository : GenericRepository<Inventory>, IInventoryRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets a specific inventory item with all related details 
        /// (purchases, usages, supplier, and meal ingredients).
        /// </summary>
        /// <param name="id">The ID of the inventory item.</param>
        /// <returns>The inventory with related entities, or null if not found.</returns>
        public Inventory GetInventoryWithDetails(int id)
        {
            return _context.Inventories
                .Include(i => i.InventoryPurchases)
                .Include(i => i.InventoryUsages)
                .Include(i => i.Supplier)
                .Include(i => i.MealIngredients)
                .FirstOrDefault(i => i.Id == id);
        }
        public decimal RecalculateCurrentQuantity(int inventoryId)
        {
            // Load inventory with purchases/usages
            var inv = _context.Inventories
                .Include(i => i.InventoryPurchases)
                .Include(i => i.InventoryUsages)
                .FirstOrDefault(i => i.Id == inventoryId);

            if (inv == null) throw new InvalidOperationException("Inventory not found.");

            var totalPurchasedGrams = inv.InventoryPurchases.Sum(p => p.QuantityAdded) * inv.UnitToGramFactor;
            var totalUsedGrams = inv.InventoryUsages.Sum(u => u.QuantityUsed);
            var remaining = totalPurchasedGrams - totalUsedGrams;

            inv.CurrentQuantity = remaining;
            _context.SaveChanges();

            return remaining;
        }

        public int RecalculateAllCurrentQuantities()
        {
            // Load all inventories with related purchases/usages in batches if needed
            var inventories = _context.Inventories
                .Include(i => i.InventoryPurchases)
                .Include(i => i.InventoryUsages)
                .ToList();

            foreach (var inv in inventories)
            {
                var totalPurchasedGrams = inv.InventoryPurchases.Sum(p => p.QuantityAdded) * inv.UnitToGramFactor;
                var totalUsedGrams = inv.InventoryUsages.Sum(u => u.QuantityUsed);
                inv.CurrentQuantity = totalPurchasedGrams - totalUsedGrams;
            }

            return _context.SaveChanges(); // returns number of state entries written
        }
    }
}
