namespace MeineMensa.Entities.Models
{
    public class TopUp
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();
    }
}
