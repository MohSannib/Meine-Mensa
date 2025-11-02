namespace MeineMensa.Entities.Models
{
    public class KitchenStaff
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string Name { get; set; }
        public string Role { get; set; } 

        public ICollection<Order> AssignedOrders { get; set; } = new List<Order>();
    }
}
