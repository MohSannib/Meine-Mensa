using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface ISupplierRepository : IGenericRepository<Supplier>
    {
        IEnumerable<Supplier> GetAllSuppliersWithInventories(); // Get all suppliers including their inventories

        Supplier GetSupplierWithDetails(int id); // Get a single supplier by ID with its related inventories
    }
}
