namespace MeineMensa.Entities.Models
{
    public class LoginHistory
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime LoginTime { get; set; }
        public string IP { get; set; }
    }
}
