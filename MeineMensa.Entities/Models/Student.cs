namespace MeineMensa.Entities.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Grade { get; set; }

        public int SchoolId { get; set; }
        public School School { get; set; }
        public int GuardianId { get; set; }
        public Guardian Guardian { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        // Navigation Properties

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<BlockedItem> BlockedItems { get; set; }  = new List<BlockedItem>();
        public ICollection<TopUp> TopUps { get; set; } = new List<TopUp>();
    }
}
