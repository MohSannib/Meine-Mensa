using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IInventoryUsageRepository : IGenericRepository<InventoryUsage>
    {
        // Get all usage records with Inventory details
        IEnumerable<InventoryUsage> GetUsagesWithDetails();

        // Calculate all usages automatically
        void CalculateAllUsages();
    }
}
