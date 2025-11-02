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
    public class GuardianReportRepository : GenericRepository<GuardianReport>, IGuardianReportRepository
    {
        private readonly ApplicationDbContext _context;

        public GuardianReportRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<GuardianReport> GetReportsByGuardian(int guardianId, string periodType)
        {
            return _context.GuardianReports
                .Where(r => r.GuardianId == guardianId && r.PeriodType == periodType)
                .ToList();
        }
    }
}
