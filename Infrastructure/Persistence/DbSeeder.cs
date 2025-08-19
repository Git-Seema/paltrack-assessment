using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Application.Abstractions;

namespace Infrastructure.Persistence;
public static class DbSeeder
{
    // Method to seed the database with initial data
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher)
    {
        // Check if there are any users in the database
        if (!await db.Users.AnyAsync())
        {
            // Hash the default password and create a demo user
            var (hash, salt) = hasher.Hash("Demo@123");
            db.Users.Add(new User { Email = "demo@demo.com", PasswordHash = hash, PasswordSalt = salt });
        }

        // Check if there are any records in the database
        if (!await db.Records.AnyAsync())
        {
            var rnd = new Random(123); // Initialize random number generator with a seed
            // Define arrays of sample data for companies, contacts, and countries
            string[] companies = { "Alpha Ltd", "Beta Corp", "Gamma Inc", "Delta LLC", "Omega SA" };
            string[] contacts = { "Ann", "Ben", "Cara", "Dion", "Ella", "Finn", "Gail", "Hugo" };
            string[] countries = { "South Africa", "USA", "UK", "Germany", "France", "Japan" };

            // Generate a list of records with random data
            var list = Enumerable.Range(1, 10).Select(i => new Record
            {
                Company = companies[rnd.Next(companies.Length)], 
                ContactName = contacts[rnd.Next(contacts.Length)], 
                Country = countries[rnd.Next(countries.Length)], 
                OrderTotal = Math.Round((decimal)rnd.NextDouble() * 10000m, 2), 
                OrderDate = DateTime.UtcNow.AddDays(-rnd.Next(120)) 
            }).ToList();

            // Add the generated records to the database
            db.Records.AddRange(list);
        }

        // Save all changes to the database
        await db.SaveChangesAsync();
    }
}
