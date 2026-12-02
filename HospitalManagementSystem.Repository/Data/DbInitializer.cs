using Microsoft.AspNetCore.Identity;
using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Repository.Data;

namespace HospitalManagementSystem.Repository.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var roleNames = new[] { "Admin", "Doctor", "Patient" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminEmail = "admin@hospital.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "Admin#12345");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (!db.Departments.Any())
            {
                db.Departments.Add(new Department { Name = "Neurology", Floor = 3 });
                db.Departments.Add(new Department { Name = "Cardiology", Floor = 2 });
                await db.SaveChangesAsync();
            }

            await db.SaveChangesAsync();
        }
    }
}