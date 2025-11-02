namespace MeineMensa.Entities.Models
{
    public class InventoryUsage
    {
        public int Id { get; set; }
        public int InventoryId { get; set; }
        public Inventory Inventory { get; set; }

        public DateTime UsageDate { get; set; }
        public decimal QuantityUsed { get; set; }
    }
}
