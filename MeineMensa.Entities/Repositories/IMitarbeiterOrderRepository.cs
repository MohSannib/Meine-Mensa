using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IMitarbeiterOrderRepository : IGenericRepository<Order>
    {
        IEnumerable<Order> GetOrdersForMitarbeiter(string? studentName = null, string? barcode = null);
        Order? GetOrderDetails(int orderId);
        void MarkOrderAsCompleted(Order order);

        
        BarcodeRecord? GetBarcodeRecord(int studentId);
    }
}
