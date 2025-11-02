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
    public class GuardianRepository : GenericRepository<Guardian>, IGuardianRepository
    {
        private readonly ApplicationDbContext _context;

        public GuardianRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
