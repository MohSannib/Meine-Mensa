using MeineMensa.DataAccess.Implementation;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeineMensa.Web.Services
{
    public class MitarbeiterOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MitarbeiterOrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        
        public IEnumerable<Order> GetOrders(string? studentName = null, string? barcode = null)
        {
            return _unitOfWork.MitarbeiterOrders.GetOrdersForMitarbeiter(studentName, barcode);
        }

        public Order? GetOrderDetails(int orderId)
        {
            return _unitOfWork.MitarbeiterOrders.GetOrderDetails(orderId);
        }

        
        public void MarkOrderAsCompleted(int orderId)
        {
            var order = _unitOfWork.MitarbeiterOrders.GetOrderDetails(orderId);
            if (order == null) return;

            _unitOfWork.MitarbeiterOrders.MarkOrderAsCompleted(order);
            _unitOfWork.Complete();
        }


        public BarcodeRecord? GetStudentBarcodeRecord(int studentId)
        {
            return _unitOfWork.MitarbeiterOrders.GetBarcodeRecord(studentId);
        }
    }
       
}
