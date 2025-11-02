using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Models
{
    public class ApplicationUser : IdentityUser

    {
        public string? Role { get; set; }
        public string? Department { get; set; }
        public string? Position { get; set; }


        //Neue Felder(Daten des Benutzers)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public string ZipCode { get; set; }

        // Navigation Properties
        public ICollection<LoginHistory> LoginHistories { get; set; } = new List<LoginHistory>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public Guardian Guardian { get; set; }
        public KitchenStaff KitchenStaff { get; set; }
        public Admin Admin { get; set; }
        public Mitarbeiter Mitarbeiter { get; set; }
        public Student Student { get; set; }
    }


}
