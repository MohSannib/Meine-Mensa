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
    public class BarcodeRecordRepository : GenericRepository<BarcodeRecord>, IBarcodeRecordRepository
    {
        private readonly ApplicationDbContext _context;

        public BarcodeRecordRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public BarcodeRecord GetByStudentId(int studentId)
        {
            return _context.Set<BarcodeRecord>()
                           .Include(b => b.Student)
                           .Include(b => b.Guardian)
                           .FirstOrDefault(b => b.StudentId == studentId);
        }

        public IEnumerable<BarcodeRecord> GetByGuardianId(int guardianId)
        {
            return _context.Set<BarcodeRecord>()
                           .Include(b => b.Student)
                           .Include(b => b.Guardian)
                           .Where(b => b.GuardianId == guardianId)
                           .ToList();
        }
    }
}
