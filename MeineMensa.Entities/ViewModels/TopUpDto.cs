using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.ViewModels
{
    public class TopUpDto
    {
        public int StudentId { get; set; }      
        public decimal Amount { get; set; }     
    }

    public class TopUpResponseDto
    {
        public int TopUpId { get; set; }        
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }      
        public DateTime CreatedAt { get; set; }
    }
}
