using MeineMensa.Entities.Models;

namespace MeineMensa.Entities.ViewModels
{
    public class LoginHistoryVM
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string Username { get; set; }
        public DateTime LoginTime { get; set; }
        public string IP { get; set; }
    }
}
