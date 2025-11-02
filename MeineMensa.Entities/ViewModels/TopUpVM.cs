namespace MeineMensa.Entities.ViewModels
{
    public class TopUpVM
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string PaymentMethod { get; set; }  
        public string Status { get; set; }         
        public ICollection<PaymentTransactionVM> PaymentTransactions { get; set; }
    }
}
