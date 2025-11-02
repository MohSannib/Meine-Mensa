namespace MeineMensa.Entities.Models
{
    public class MenuPlan
    {
        public int Id { get; set; }

        public int MealId { get; set; }
        public Meal Meal { get; set; }

        public DateTime Date { get; set; }

        // MealType indicates whether it is Lunch, Dinner, etc.
        public string MealType { get; set; }

        // Optional notes or special instructions for the day
        public string? Notes { get; set; }

        // Determines if this plan is currently active or disabled
        public bool IsActive { get; set; }
    }
}