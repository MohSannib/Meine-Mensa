namespace MeineMensa.Entities.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; }           // Offen, Bezahlt, Abgeschlossen
        public int? KitchenStaffId { get; set; }
        public KitchenStaff KitchenStaff { get; set; }

        public ICollection<OrderMeal> OrderMeals { get; set; } = new List<OrderMeal>();
        public ICollection<OrderDrink> OrderDrinks { get; set; } = new List<OrderDrink>();
    }
    public enum OrderStatus
    {
        Offen,
        Bezahlt,
        Abgeschlossen,
        Abgebrochen
    }
}
