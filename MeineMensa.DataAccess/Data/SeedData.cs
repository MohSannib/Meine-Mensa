using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace MeineMensa.DataAccess.Data
{
    public static class SeedData
    {
        /// <summary>
        /// Initializes default roles and Admin user.
        /// Also creates a corresponding Admin record in Admin table.
        /// Applies any pending migrations.
        /// </summary>
        /// <param name="serviceProvider">Service provider for DI</param>
        /// <param name="unitOfWork">UnitOfWork to access repositories</param>
        public static async Task InitializeAsync(IServiceProvider serviceProvider, IUnitOfWork unitOfWork)
        {
            // Get ApplicationDbContext from DI for migrations
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Apply any pending migrations
            try
            {
                await context.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                // Log or handle migration exceptions if needed
                throw new InvalidOperationException("Database migration failed.", ex);
            }

            // Get role and user managers from DI
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Define default roles
            string[] roles = { SD.AdminRole, SD.MitarbeiterRole, SD.ElternRole, SD.SchuelerRole, SD.KitchenStaffRole };

            // Ensure roles exist
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Default Admin credentials
            string adminEmail = "admin@meinemensa.de";
            string adminPassword = "Admin123!";

            // Check if Admin user already exists
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                // Create Admin ApplicationUser
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Administrator",
                    EmailConfirmed = true,
                    Role = SD.AdminRole ?? "Admin",
                    Position = "Administrator",
                    Department = "Administration",
                    City = "N/A",
                    Street = "N/A",
                    HouseNumber = "0",
                    ZipCode = "00000"
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    // Assign Admin role
                    await userManager.AddToRoleAsync(adminUser, SD.AdminRole);

                    // Create corresponding Admin record
                    var adminRecord = unitOfWork.Admins.GetFirstOrDefault(a => a.UserId == adminUser.Id);
                    if (adminRecord == null)
                    {
                        adminRecord = new Admin
                        {
                            UserId = adminUser.Id,
                            Department = adminUser.Department
                        };

                        unitOfWork.Admins.Add(adminRecord);
                        unitOfWork.Complete();
                    }
                }
            }
        }
    }

}
