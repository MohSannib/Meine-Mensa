using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Meals = new MealRepository(_context);
            Drinks = new DrinkRepository(_context);
            Orders = new OrderRepository(_context);
            Students = new StudentRepository(_context);
            Guardians = new GuardianRepository(_context);
            Schools = new SchoolRepository(_context);
            ApplicationUser = new ApplicationUserRepository(_context);
            Admins = new AdminRepository(_context);
            Users = new UsersRepository(_context);
            MenuPlans = new MenuPlanRepository(_context);
            BlockedItems = new BlockedItemRepository(_context);
            PaymentTransactions = new PaymentTransactionRepository(_context);
            TopUps = new TopUpRepository(_context);
            AdminOrders = new AdminOrderRepository(_context);
            BarcodeRecords = new BarcodeRecordRepository(_context);
            MitarbeiterOrders = new MitarbeiterOrderRepository(_context);
            Suppliers = new SupplierRepository(_context);
            Inventories = new InventoryRepository(_context);
            InventoryPurchases = new InventoryPurchaseRepository(_context);
            MealIngredients = new MealIngredientRepository(_context);
            InventoryUsages = new InventoryUsageRepository(_context);
            GuardianReports = new GuardianReportRepository(_context);
            Reports = new ReportRepository(_context);

        }
        public IMealRepository Meals { get; private set; }
        public IDrinkRepository Drinks { get; private set; }
        public IOrderRepository Orders { get; private set; }
        public IStudentRepository Students { get; private set; }
        public IGuardianRepository Guardians { get; private set; }
        public ISchoolRepository Schools { get; private set; }
        public IApplicationUserRepository ApplicationUser { get; private set; }
        public IAdminRepository Admins { get; private set; }
        public IUsersRepository Users { get; private set; }
        public IMenuPlanRepository MenuPlans { get; private set; }
        public IBlockedItemRepository BlockedItems { get; private set; }
        public IPaymentTransactionRepository PaymentTransactions { get; private set; }
        public ITopUpRepository TopUps { get; private set; }
        public IAdminOrderRepository AdminOrders { get; private set; }
        public IBarcodeRecordRepository BarcodeRecords { get; private set; }
        public IMitarbeiterOrderRepository MitarbeiterOrders { get; private set; }
        public ISupplierRepository Suppliers { get; private set; }
        public IInventoryRepository Inventories { get; private set; }
        public IInventoryPurchaseRepository InventoryPurchases { get; private set; }
        public IMealIngredientRepository MealIngredients { get; private set; }
        public IInventoryUsageRepository InventoryUsages { get; private set; }
        public IGuardianReportRepository GuardianReports { get; private set; }
        public IReportRepository Reports { get; private set; }



        public int Complete()
        {
            return _context.SaveChanges();
        }
        public void Update<T>(T entity) where T : class
        {
            _context.Set<T>().Update(entity);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
