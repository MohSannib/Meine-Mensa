using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MeineMensa.Entities.ViewModels
{
    public class MenuPlanVM
    {
        public int Id { get; set; }

        public int MealId { get; set; }

        // Optional: for display purposes only
        [ValidateNever]
        public string MealName { get; set; }

        public DateTime Date { get; set; }

        // Lunch, Dinner, etc.
        public string MealType { get; set; }

        // Notes or special instructions
        public string Notes { get; set; }

        // Active/Inactive plan
        public bool IsActive { get; set; }
        public int AvailableQuantity { get; set; }
    }

}
