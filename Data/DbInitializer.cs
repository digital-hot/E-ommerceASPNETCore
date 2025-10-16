using EСommerceASPNETCore.Models;
using Microsoft.AspNetCore.Identity;

namespace EСommerceASPNETCore.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

            string adminEmail = "admin@example.com";
            string adminPassword = "Admin123!";
            string adminRole = "Admin";
            string userRole = "User";

            //  Створюємо роль Admin, якщо її немає
            if (!await roleManager.RoleExistsAsync(userRole))
            {
                await roleManager.CreateAsync(new IdentityRole(userRole));
            }

            //  Створюємо роль Admin, якщо її немає
            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }

            // Створюємо адміністратора, якщо його немає
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, adminRole);
                    Console.WriteLine($"Створено адміністратора: {adminEmail}");
                }
                else
                {
                    Console.WriteLine("Помилка при створенні адміністратора:");
                    foreach (var error in result.Errors)
                        Console.WriteLine($"   - {error.Description}");
                }
            }
        }
    }
}
