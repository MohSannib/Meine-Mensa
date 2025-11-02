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
    public class SchoolRepository : GenericRepository<School>, ISchoolRepository
    {
        private readonly ApplicationDbContext _context;

        public SchoolRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<School> GetByName(string name)
        {
            return _context.Schools.Where(s => s.Name.Contains(name)).ToList();
        }
    }
}
