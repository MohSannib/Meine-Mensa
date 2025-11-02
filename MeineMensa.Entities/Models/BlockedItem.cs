namespace MeineMensa.Entities.Models
{
    public class BlockedItem
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int? MealId { get; set; }
        public Meal Meal { get; set; }

        public int? DrinkId { get; set; }
        public Drink Drink { get; set; }
    }
}
