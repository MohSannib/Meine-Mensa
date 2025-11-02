using MeineMensa.Entities;
using MeineMensa.Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        
        {            
        }

        public DbSet<LoginHistory> LoginHistories { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<School> Schools { get; set; }

        public DbSet<Meal> Meals { get; set; }
        public DbSet<Drink> Drinks { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderMeal> OrderMeals { get; set; }
        public DbSet<OrderDrink> OrderDrinks { get; set; }
        public DbSet<MenuPlan> MenuPlans { get; set; }

        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryUsage> InventoryUsages { get; set; }
        public DbSet<MealIngredient> MealIngredients { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<TopUp> TopUps { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<BlockedItem> BlockedItems { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<KitchenStaff> KitchenStaffs { get; set; }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Mitarbeiter> Mitarbeiters { get; set; }
        public DbSet<Report> Reports { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<BarcodeRecord> BarcodeRecords { get; set; }
        public DbSet<InventoryPurchase> InventoryPurchases { get; set; }
        public DbSet<GuardianReport> GuardianReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Primary Key
            modelBuilder.Entity<ApplicationUser>().HasKey(u => u.Id);

            // Decimal Precision
            modelBuilder.Entity<Drink>().Property(d => d.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Meal>().Property(m => m.Price).HasPrecision(18, 2);
            modelBuilder.Entity<MealIngredient>().Property(mi => mi.QuantityRequired).HasPrecision(18, 2);
            modelBuilder.Entity<Inventory>().Property(i => i.PurchasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<InventoryUsage>().Property(iu => iu.QuantityUsed).HasPrecision(18, 2);
            modelBuilder.Entity<OrderMeal>().Property(om => om.Price).HasPrecision(18, 2);
            modelBuilder.Entity<OrderDrink>().Property(od => od.Price).HasPrecision(18, 2);
            modelBuilder.Entity<TopUp>().Property(t => t.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<PaymentTransaction>().Property(pt => pt.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<Report>().Property(r => r.TotalRevenue).HasPrecision(18, 2);

            // One-to-One Relationships
            modelBuilder.Entity<Guardian>()
                .HasOne(g => g.User)
                .WithOne(u => u.Guardian)
                .HasForeignKey<Guardian>(g => g.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KitchenStaff>()
                .HasOne(k => k.User)
                .WithOne(u => u.KitchenStaff)
                .HasForeignKey<KitchenStaff>(k => k.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mitarbeiter>()
                .HasOne(m => m.User)
                .WithOne(u => u.Mitarbeiter)
                .HasForeignKey<Mitarbeiter>(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // One-to-Many Relationships
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Guardian)
                .WithMany(g => g.Students)
                .HasForeignKey(s => s.GuardianId)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<Student>()
                .HasOne(s => s.School)
                .WithMany(sch => sch.Students)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Supplier)
                .WithMany(s => s.Inventories)
                .HasForeignKey(i => i.SupplierId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.KitchenStaff)
                .WithMany(k => k.AssignedOrders)
                .HasForeignKey(o => o.KitchenStaffId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<OrderMeal>()
                .HasOne(om => om.Order)
                .WithMany(o => o.OrderMeals)
                .HasForeignKey(om => om.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDrink>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDrinks)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MealIngredient>()
                .HasOne(mi => mi.Meal)
                .WithMany(m => m.MealIngredients)
                .HasForeignKey(mi => mi.MealId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MealIngredient>()
                .HasOne(mi => mi.Inventory)
                .WithMany(i => i.MealIngredients)
                .HasForeignKey(mi => mi.InventoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PaymentTransaction>()
                .HasOne(pt => pt.TopUp)
                .WithMany(t => t.PaymentTransactions)
                .HasForeignKey(pt => pt.TopUpId)
                .OnDelete(DeleteBehavior.Cascade);
        }


    }
}
