using Library.Entities.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Library.API.Data
{
    public class SeededRoles
    {
        public static async Task EnsurePopulatedAsync(
            IApplicationBuilder app)
        {
            using IServiceScope scope =
                app.ApplicationServices.CreateScope();

            LibraryContext context = scope.ServiceProvider
                .GetRequiredService<LibraryContext>();

            if (context.Database.IsRelational())
            {
                if ((await context.Database.GetPendingMigrationsAsync()).Any())
                {
                    await context.Database.MigrateAsync();
                }
            }

            RoleManager<Role> roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<Role>>();

            await CreateRole("Admin");
            await CreateRole("Author");
            await CreateRole("User");

            async Task CreateRole(string roleName)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    return;
                }

                IdentityResult result = await roleManager.CreateAsync(
                    new Role { Name = roleName });

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role {roleName}: " +
                        string.Join(", ", result.Errors.Select(
                            error => error.Description)));
                }
            }
        }
    }
}
