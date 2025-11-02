using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Models
{
    public class BarcodeRecord
    {
        public int Id { get; set; }

        
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int? GuardianId { get; set; }
        public Guardian? Guardian { get; set; }

        
        public string Barcode { get; set; }

        
        public bool AllowCredit { get; set; } = false;

        
        public string? StudentImagePath { get; set; }
        public string BarcodeImagePath { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
