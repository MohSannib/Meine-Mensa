using MeineMensa.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.Entities.Repositories
{
    public interface IUnitOfWork:IDisposable
    {
        IMealRepository Meals { get; }
        IDrinkRepository Drinks { get; }
        IOrderRepository Orders { get; }
        IStudentRepository Students { get; }
        ISchoolRepository Schools { get; }
        IGuardianRepository Guardians { get; }
        IApplicationUserRepository ApplicationUser { get; }
        IAdminRepository Admins { get; }
        IUsersRepository Users { get; }
        IMenuPlanRepository MenuPlans { get; }
        IBlockedItemRepository BlockedItems { get; }
        IPaymentTransactionRepository PaymentTransactions { get; }
        ITopUpRepository TopUps { get; }
        IAdminOrderRepository AdminOrders { get; }
        IBarcodeRecordRepository BarcodeRecords { get; }
        IMitarbeiterOrderRepository MitarbeiterOrders { get; }
        ISupplierRepository Suppliers { get; }
        IInventoryRepository Inventories { get; }
        IInventoryPurchaseRepository InventoryPurchases { get; }
        IMealIngredientRepository MealIngredients { get; }
        IInventoryUsageRepository InventoryUsages { get; }
        IGuardianReportRepository GuardianReports { get; }
        IReportRepository Reports { get; }

        int Complete();
        void Update<T>(T entity) where T : class;
    }
}
