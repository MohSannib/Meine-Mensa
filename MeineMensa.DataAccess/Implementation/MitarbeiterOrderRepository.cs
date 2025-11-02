using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Implementation
{
    public class MitarbeiterOrderRepository : GenericRepository<Order>, IMitarbeiterOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public MitarbeiterOrderRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        
        public IEnumerable<Order> GetOrdersForMitarbeiter(string? studentName = null, string? barcode = null)
        {
            IQueryable<Order> query = _context.Orders
                .Include(o => o.Student)
                    .ThenInclude(s => s.School)
                .Include(o => o.KitchenStaff)
                .Include(o => o.OrderMeals)
                    .ThenInclude(om => om.Meal)
                .Include(o => o.OrderDrinks)
                    .ThenInclude(od => od.Drink);

            if (!string.IsNullOrEmpty(studentName))
            {
                query = query.Where(o =>
                    o.Student.FirstName.Contains(studentName) ||
                    o.Student.LastName.Contains(studentName));
            }

            if (!string.IsNullOrEmpty(barcode))
            {
                query = from order in query
                        join record in _context.BarcodeRecords
                        on order.StudentId equals record.StudentId
                        where record.Barcode == barcode
                        select order;
            }

            return query.ToList();
        }

        
        public Order? GetOrderDetails(int orderId)
        {
            return _context.Orders
                .Include(o => o.Student)
                    .ThenInclude(s => s.School)
                .Include(o => o.KitchenStaff)
                .Include(o => o.OrderMeals)
                    .ThenInclude(om => om.Meal)
                .Include(o => o.OrderDrinks)
                    .ThenInclude(od => od.Drink)
                .FirstOrDefault(o => o.Id == orderId);
        }

        
        public void MarkOrderAsCompleted(Order order)
        {
            order.Status = OrderStatus.Abgeschlossen;
            _context.Orders.Update(order);
        }


        public BarcodeRecord? GetBarcodeRecord(int studentId)
        {
            return _context.BarcodeRecords.FirstOrDefault(b => b.StudentId == studentId);
        }
    }
}
