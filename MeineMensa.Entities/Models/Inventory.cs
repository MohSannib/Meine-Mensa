namespace MeineMensa.Entities.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal UnitToGramFactor { get; set; }
        public int? SupplierId { get; set; }
        public Supplier Supplier { get; set; }
        public decimal CurrentQuantity { get; set; }
        public decimal RemainingUnits { get; set; }

        public ICollection<MealIngredient> MealIngredients { get; set; } = new List<MealIngredient>();
        public ICollection<InventoryUsage> InventoryUsages { get; set; } = new List<InventoryUsage>();
        public ICollection<InventoryPurchase> InventoryPurchases { get; set; } = new List<InventoryPurchase>();
    }
}
