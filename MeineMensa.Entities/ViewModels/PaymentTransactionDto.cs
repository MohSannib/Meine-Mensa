using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.ViewModels
{
    public class PaymentTransactionDto
    {
        public int TopUpId { get; set; }        
        public string TransactionId { get; set; } 
        public decimal Amount { get; set; }
        public string Status { get; set; }      
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class PaymentTransactionResponseDto
    {
        public int Id { get; set; }
        public int TopUpId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
