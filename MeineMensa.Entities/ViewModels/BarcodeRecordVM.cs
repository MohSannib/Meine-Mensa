using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.ViewModels
{
    public class BarcodeRecordVM
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; }

        public string? GuardianName { get; set; }

        public string Barcode { get; set; }

        public string? BarcodeImagePath { get; set; }

        public bool AllowCredit { get; set; }

        public string? StudentImagePath { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
