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
    public class PaymentTransactionRepository : GenericRepository<PaymentTransaction>, IPaymentTransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentTransactionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public PaymentTransaction GetByTransactionId(string transactionId)
        {
            return _context.PaymentTransactions
                           .Include(p => p.TopUp)
                           .FirstOrDefault(t => t.TransactionId == transactionId);
        }
    }
}
