namespace MeineMensa.Entities.Models
{
    public class Meal
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public int AvailableQuantity { get; set; }

        public ICollection<MealIngredient> MealIngredients { get; set; } = new List<MealIngredient>();
        public ICollection<OrderMeal> OrderMeals { get; set; } = new List<OrderMeal>();
        public ICollection<BlockedItem> BlockedItems { get; set; } = new List<BlockedItem>();
    }
}
