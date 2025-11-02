namespace MeineMensa.Entities.ViewModels
{
    public class PaymentTransactionVM
    {
        public int Id { get; set; }
        public int TopUpId { get; set; }
        public string TransactionId { get; set; }
        public string Status { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }  
        public DateTime CreatedAt { get; set; }
    }
}
