using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IPaymentTransactionRepository : IGenericRepository<PaymentTransaction>
    {
        PaymentTransaction GetByTransactionId(string transactionId);
    }
}
