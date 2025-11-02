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
    public class TopUpRepository : GenericRepository<TopUp>, ITopUpRepository
    {
        private readonly ApplicationDbContext _context;

        public TopUpRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public TopUp GetByIdWithTransactions(int topUpId)
        {
            return _context.TopUps
                .Include(t => t.PaymentTransactions)
                .Include(t => t.Student)
                .ThenInclude(s => s.User)
                .SingleOrDefault(t => t.Id == topUpId);
        }

        public IEnumerable<TopUp> GetByGuardianId(int guardianId)
        {
            return _context.Students
                .Where(s => s.GuardianId == guardianId)
                .Include(s => s.TopUps)
                .ThenInclude(t => t.PaymentTransactions)
                .SelectMany(s => s.TopUps)
                .OrderByDescending(t => t.Date)
                .ToList();
        }
    }
}
