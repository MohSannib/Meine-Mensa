using MeineMensa.Entities.Models;

namespace MeineMensa.Entities.ViewModels
{
    public class KitchenStaffVM
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public ICollection<OrderVM> AssignedOrders { get; set; }
    }
}
