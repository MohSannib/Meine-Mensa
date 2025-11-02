using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IInventoryRepository : IGenericRepository<Inventory>
    {

        Inventory GetInventoryWithDetails(int id);

        /// <summary>
        /// Recalculate and set CurrentQuantity for a specific inventory by reading purchases/usages.
        /// Returns the new current quantity.
        /// </summary>
        decimal RecalculateCurrentQuantity(int inventoryId);

        /// <summary>
        /// Recalculate CurrentQuantity for all inventories in bulk and return number updated.
        /// </summary>
        int RecalculateAllCurrentQuantities();
    }
}
