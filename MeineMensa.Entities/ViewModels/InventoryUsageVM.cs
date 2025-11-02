namespace MeineMensa.Entities.ViewModels
{
    public class InventoryUsageVM
    {
        public int Id { get; set; }
        public int InventoryId { get; set; }
        public string InventoryName { get; set; }
        public DateTime UsageDate { get; set; }
        public decimal QuantityUsed { get; set; }
    }
}
