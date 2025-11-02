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
    public class InventoryPurchaseRepository : GenericRepository<InventoryPurchase>, IInventoryPurchaseRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryPurchaseRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public InventoryPurchase GetPurchaseWithDetails(int id)
        {
            return _context.InventoryPurchases
                .Include(p => p.Inventory)
                .ThenInclude(i => i.Supplier)
                .SingleOrDefault(p => p.Id == id);
        }

        public IEnumerable<InventoryPurchase> GetPurchasesByInventoryId(int inventoryId)
        {
            return _context.InventoryPurchases
                .Include(p => p.Inventory)
                .ThenInclude(i => i.Supplier)
                .Where(p => p.InventoryId == inventoryId)
                .ToList();
        }
    }
}
