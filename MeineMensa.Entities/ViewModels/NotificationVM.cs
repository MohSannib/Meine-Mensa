using MeineMensa.Entities.Models;

namespace MeineMensa.Entities.ViewModels
{
    public class NotificationVM
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string Username { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }
}
