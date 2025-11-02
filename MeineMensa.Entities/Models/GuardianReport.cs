using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Models
{
    public class GuardianReport
    {
        public int Id { get; set; }        
        public int GuardianId { get; set; }
        public Guardian Guardian { get; set; }
        public int? StudentId { get; set; }
        public Student? Student { get; set; }
        public DateTime ReportDate { get; set; }
        public string PeriodType { get; set; }
        public int TotalOrders { get; set; }       
        public decimal TotalSpent { get; set; }    
        public int TotalStudents { get; set; }      
        public string FavoriteMeal { get; set; }    
        public string Notes { get; set; }
    }
}
