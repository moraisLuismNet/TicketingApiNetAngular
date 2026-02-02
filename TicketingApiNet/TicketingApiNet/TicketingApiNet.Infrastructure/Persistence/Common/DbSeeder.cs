using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Infrastructure.Persistence.Common;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        var seedUsers = new List<User>
        {
            new User
            {
                Username = "luism.desarrollo",
                Email = "luism.desarrollo@gmail.com",
                FullName = "luism.desarrollo",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                Role = UserRole.Admin,
                IsActive = true
            },
            new User
            {
                Username = "LuismDev",
                Email = "morais.luism.dev@gmail.com",
                FullName = "LuismDev",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                Role = UserRole.Agent,
                IsActive = true
            },
            new User
            {
                Username = "LuisM",
                Email = "morais.luism.net@gmail.com",
                FullName = "LuisM",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("12345678"),
                Role = UserRole.Customer,
                IsActive = true
            }
        };

        foreach (var seedUser in seedUsers)
        {
            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Username == seedUser.Username);
            if (existingUser != null)
            {
                // Update properties if they differ
                existingUser.Email = seedUser.Email;
                existingUser.FullName = seedUser.FullName;
                existingUser.Role = seedUser.Role;
                existingUser.IsActive = seedUser.IsActive;
                // Optionally update password hash if needed, but usually we don't want to reset it if it changed
                // existingUser.PasswordHash = seedUser.PasswordHash; 
                
                context.Users.Update(existingUser);
            }
            else
            {
                await context.Users.AddAsync(seedUser);
            }
        }

        // FULL RESET: Remove all tickets, attachments, and notifications to ensure no more 404 errors
        Console.WriteLine("[DbSeeder] Performing full reset: Deleting all tickets, attachments, and notifications...");
        
        context.TicketAttachments.RemoveRange(context.TicketAttachments);
        context.Notifications.RemoveRange(context.Notifications);
        context.Tickets.RemoveRange(context.Tickets);
        
        await context.SaveChangesAsync();
        Console.WriteLine("[DbSeeder] Full reset complete. System is now clean.");
    }
}
