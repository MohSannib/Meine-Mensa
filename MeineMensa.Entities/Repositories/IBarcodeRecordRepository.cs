using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IBarcodeRecordRepository : IGenericRepository<BarcodeRecord>
    {
        BarcodeRecord GetByStudentId(int studentId);
        IEnumerable<BarcodeRecord> GetByGuardianId(int guardianId);
    }
}
