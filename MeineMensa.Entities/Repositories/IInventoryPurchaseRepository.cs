using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IInventoryPurchaseRepository : IGenericRepository<InventoryPurchase>
    {
        // Get purchase with related Inventory and Supplier
        InventoryPurchase GetPurchaseWithDetails(int id);

        // Optional: Get all purchases for a specific Inventory
        IEnumerable<InventoryPurchase> GetPurchasesByInventoryId(int inventoryId);
    }
}
