using MeineMensa.Entities.Models;

namespace MeineMensa.Entities.ViewModels
{
    public class GuardianVM
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string Name { get; set; }
        public ICollection<StudentVM> Students { get; set; }
        public ICollection<TopUpVM> TopUps { get; set; }
    }
}
