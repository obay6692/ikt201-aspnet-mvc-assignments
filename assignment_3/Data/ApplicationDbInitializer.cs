using System.Linq;
using System.Threading.Tasks;
using assignment_3.Models;
using assignment_3.Models;
using Microsoft.EntityFrameworkCore;

namespace assignment_3.Data
{
    public static class ApplicationDbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated(); // check if daabase created 

            if (context.GuestbookEntries.Any())
            {
                return; // Database created
            }

            var entries = new GuestbookEntry[]
            {
                new GuestbookEntry { Name = "Jens Stoltrnberg", Title = "first enttry", Message = "Hello, this is." }
                // Add mer daaatatatat
            };

            foreach (var entry in entries)
            {
                context.GuestbookEntries.Add(entry);
            }

            await context.SaveChangesAsync();
        }
    }
}