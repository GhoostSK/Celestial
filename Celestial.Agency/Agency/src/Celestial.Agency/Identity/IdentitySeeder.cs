using Celestial.Agency.Api.Identity.Model;
using Microsoft.AspNetCore.Identity;

namespace Celestial.Agency.Api.Identity;

/// <summary>
///     نقش‌های پایه و یک حساب مدیر اولیه را در اولین اجرا می‌سازد تا پنل مدیریت
///     از همان ابتدا قابل استفاده باشد. اگر حساب مدیر از قبل وجود داشته باشد دست‌نخورده می‌ماند.
/// </summary>
public static class IdentitySeeder
{
    public const string AdminRole = "Admin";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeeder));

        if (!await roleManager.RoleExistsAsync(AdminRole))
            await roleManager.CreateAsync(new IdentityRole(AdminRole));

        var userName = configuration["AdminAccount:UserName"] ?? "admin";
        var password = configuration["AdminAccount:Password"] ?? "Admin@12345";

        var admin = await userManager.FindByNameAsync(userName);

        if (admin == null)
        {
            admin = new User
            {
                UserName = userName,
                Name = configuration["AdminAccount:Name"] ?? "System",
                LastName = configuration["AdminAccount:LastName"] ?? "Administrator",
                PhoneNumber = configuration["AdminAccount:PhoneNumber"] ?? "09000000000",
                PhoneNumberConfirmed = true,
                NationalCode = "0000000000"
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                logger.LogError("Could not create the default admin account: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            logger.LogInformation("Default admin account '{UserName}' created.", userName);
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
            await userManager.AddToRoleAsync(admin, AdminRole);
    }
}
