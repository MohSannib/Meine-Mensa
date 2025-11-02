namespace MeineMensa.Entities.Models
{
    public class Guardian
    {
        public int Id { get; set; }
        public string UserId { get; set; } 
        public ApplicationUser User { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<TopUp> TopUps { get; set; } = new List<TopUp>();
    }
}
