using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MeineMensa.Entities.ViewModels
{
    public class MealIngredientVM
    {
        public int Id { get; set; }

        // Dropdown for selecting a Meal
        public int MealId { get; set; }

        [ValidateNever]
        public string MealName { get; set; }

        // Dropdown for selecting an Inventory item
        public int InventoryId { get; set; }

        [ValidateNever]
        public string InventoryName { get; set; }

        // How much of this ingredient is needed per meal
        public decimal QuantityRequired { get; set; }
    }
}
