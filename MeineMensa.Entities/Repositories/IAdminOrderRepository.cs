using MeineMensa.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IAdminOrderRepository : IGenericRepository<Order>
    {
        IEnumerable<Order> GetAllOrdersWithDetails();

        // Get a single order with all related details by Id
        Order GetOrderDetails(int orderId);

        // Update order status
        void UpdateOrderStatus(Order order, OrderStatus newStatus);
    }
}
