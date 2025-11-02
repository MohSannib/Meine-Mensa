namespace MeineMensa.Entities.Models
{
    public class MealIngredient
    {
        public int Id { get; set; }
        public int MealId { get; set; }
        public Meal Meal { get; set; }

        public int InventoryId { get; set; }
        public Inventory Inventory { get; set; }

        public decimal QuantityRequired { get; set; }
    }
}
