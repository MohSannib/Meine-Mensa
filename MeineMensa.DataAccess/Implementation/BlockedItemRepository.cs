using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Implementation
{
    public class BlockedItemRepository : GenericRepository<BlockedItem>, IBlockedItemRepository
    {
        private readonly ApplicationDbContext _context;

        public BlockedItemRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<BlockedItem> GetBlockedItemsByStudent(int studentId)
        {
            return _context.BlockedItems
                           .Where(b => b.StudentId == studentId)
                           .ToList();
        }
    }
}
