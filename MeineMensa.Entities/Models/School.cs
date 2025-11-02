namespace MeineMensa.Entities.Models
{
    public class School
    {
        public int Id { get; set; }
        public string Name { get; set; }       // Name der Schule
        public string Address { get; set; }    // Adresse der Schule
        public string SchoolLogo { get; set; } // Logo der Schule
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
