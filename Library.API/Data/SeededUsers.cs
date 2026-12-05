using Microsoft.Extensions.Configuration;
using Library.Entities.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.API.Data
{
    public static class SeededUsers
    {
        static readonly User Admin1 = new User { Id= "1", CreatedAt = DateTime.Now, Email = "admin1@library.com", FirstName = "Admin1", LastName = "SeededAdmin", UserName = "Admin1" };
        static readonly User Admin2 = new User { Id = "2", CreatedAt = DateTime.Now, Email = "admin2@library.com", FirstName = "Admin2", LastName = "SeededAdmin", UserName = "Admin2" };
        static readonly User Author1 = new User { Id = "3", CreatedAt = DateTime.Now, Email = "author1@library.com", FirstName = "author1", LastName = "SeededAuthor", UserName = "Author1" };
        static readonly User User1 = new User { Id = "5", CreatedAt = DateTime.Now, Email = "user1@library.com", FirstName = "user1", LastName = "SeededUser", UserName = "User1" };
        static readonly User User2 = new User { Id = "6", CreatedAt = DateTime.Now, Email = "user2@library.com", FirstName = "user2", LastName = "SeededUser", UserName = "User2" };
        static readonly User User3 = new User { Id = "7", CreatedAt = DateTime.Now, Email = "user3@library.com", FirstName = "user3", LastName = "SeededUser", UserName = "User3" };

        static UserManager<User> _userManager;

        public static async void EnsurePopulated(IApplicationBuilder app)
        {
            var context = app.ApplicationServices
                .CreateScope().ServiceProvider
                .GetRequiredService<LibraryContext>();
            if (context.Database.IsRelational())
                if ((await context.Database.GetPendingMigrationsAsync()).Any())
                    await context.Database.MigrateAsync();

            _userManager = app.ApplicationServices
                .CreateScope().ServiceProvider
                .GetRequiredService<UserManager<User>>();


            IConfiguration configuration = app.ApplicationServices
                .GetRequiredService<IConfiguration>();

            string defaultPassword =
                configuration["SeedSettings:DefaultPassword"];

            if (string.IsNullOrWhiteSpace(defaultPassword))
            {
                throw new InvalidOperationException(
                    "Seed user password is not configured.");
            }
            await CreateUser(Admin1, "Admin", defaultPassword);
            await CreateUser(Admin2, "Admin", defaultPassword);
            await CreateUser(Author1, "Author", defaultPassword);
            await CreateUser(User1, "User", defaultPassword);
            await CreateUser(User2, "User", defaultPassword);
            await CreateUser(User3, "User", defaultPassword);

            static async Task CreateUser(User defaultUser, string role, string password)
            {
                var user = await _userManager.FindByNameAsync(defaultUser.UserName);
                if (user == null)
                    user = await _userManager.FindByEmailAsync(defaultUser.Email);
                if (user != null) return;

                var createUser = await _userManager.CreateAsync(defaultUser, password);
                if (createUser.Succeeded) await _userManager.AddToRoleAsync(defaultUser, role);
            }

        }
    }


}
