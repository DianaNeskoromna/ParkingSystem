using Microsoft.AspNetCore.Identity;

namespace ParkingApp.Config;

public static class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        string[] roles = { "admin", "user", "desktop" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminUser = await userManager.FindByEmailAsync("admin@local");
        if (adminUser == null)
        {
            adminUser = new IdentityUser { UserName = "admin@local", Email = "admin@local" };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "admin");
        }

        var desktopUser = await userManager.FindByNameAsync("desktop-user");
        if (desktopUser == null)
        {
            desktopUser = new IdentityUser { UserName = "desktop-user" };
            await userManager.CreateAsync(desktopUser);
            await userManager.AddToRoleAsync(desktopUser, "desktop");
        }
    }
}
