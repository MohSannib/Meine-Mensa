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
    public class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
    {
        private readonly ApplicationDbContext _context;

        public SupplierRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Supplier> GetAllSuppliersWithInventories()
        {
            return _context.Suppliers
                .Include(s => s.Inventories) // Include related inventories
                .ToList();
        }

        public Supplier GetSupplierWithDetails(int id)
        {
            return _context.Suppliers
                .Include(s => s.Inventories) // Include related inventories
                .FirstOrDefault(s => s.Id == id);
        }
    }
}
