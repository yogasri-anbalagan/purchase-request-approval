using Microsoft.AspNetCore.Identity;

namespace PurchaseApproval.Development;

public static class DemoAccountSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var employeePassword = configuration["DemoAccounts:EmployeePassword"];
        var managerPassword = configuration["DemoAccounts:ManagerPassword"];

        if (string.IsNullOrWhiteSpace(employeePassword) ||
            string.IsNullOrWhiteSpace(managerPassword))
        {
            throw new InvalidOperationException(
                "Set both demo account passwords in user secrets before seeding.");
        }

        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();

        await EnsureAccountAsync(
            users, roles, "demo-employee", "employee", "Requester", employeePassword);

        await EnsureAccountAsync(
            users, roles, "demo-manager", "manager", "Approver", managerPassword);
    }

    private static async Task EnsureAccountAsync(
        UserManager<IdentityUser> users,
        RoleManager<IdentityRole> roles,
        string userId,
        string username,
        string roleName,
        string password)
    {
        if (!await roles.RoleExistsAsync(roleName))
        {
            EnsureSucceeded(await roles.CreateAsync(new IdentityRole(roleName)));
        }

        var user = await users.FindByIdAsync(userId);

        if (user is null)
        {
            user = new IdentityUser
            {
                Id = userId,
                UserName = username
            };

            EnsureSucceeded(await users.CreateAsync(user, password));
        }

        if (!await users.IsInRoleAsync(user, roleName))
        {
            EnsureSucceeded(await users.AddToRoleAsync(user, roleName));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException(errors);
        }
    }
}