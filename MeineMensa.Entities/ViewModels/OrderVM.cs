namespace MeineMensa.Entities.ViewModels
{
    public class OrderVM
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string KitchenStaffName { get; set; }
        public decimal Total { get; set; }

        public List<OrderMealVM> OrderMeals { get; set; } = new List<OrderMealVM>();
        public List<OrderDrinkVM> OrderDrinks { get; set; } = new List<OrderDrinkVM>();

    }
}
