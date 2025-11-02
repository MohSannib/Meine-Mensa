using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IReportRepository : IGenericRepository<Report>
    {
        // Generate and store a daily report
        Report GenerateDailyReport(DateTime reportDate);

        // Get all reports ordered by date
        IEnumerable<Report> GetAllReports();

        // Get a single report by Id
        Report GetReportById(int id);
    }
}
