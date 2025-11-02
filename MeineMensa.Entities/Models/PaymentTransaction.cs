namespace MeineMensa.Entities.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }
        public int TopUpId { get; set; }
        public TopUp TopUp { get; set; }
        public string TransactionId { get; set; }
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public enum PaymentStatus
    {
        Offen,
        Bezahlt,
        Fehlgeschlagen
    }
}
