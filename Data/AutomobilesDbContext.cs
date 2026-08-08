using AutomobilesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AutomobilesAPI.Data;

public class AutomobilesDbContext : DbContext
{
    public AutomobilesDbContext(DbContextOptions<AutomobilesDbContext> options)
        : base(options) { }

    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Sale> Sales { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Vehicle)
            .WithMany()
            .HasForeignKey(s => s.VehicleId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Customer)
            .WithMany()
            .HasForeignKey(s => s.CustomerId);
    }
}

public class SeedData
{
    public static void Initialize(AutomobilesDbContext context)
    {
        if (context.Vehicles.Any()) return;

        var vehicles = new Vehicle[]
        {
            new Vehicle
            {
                Make = "Toyota",
                Model = "Camry",
                Year = 2023,
                Color = "Silver",
                Price = 28000,
                VIN = "4T1BF1AK5CU123456",
                Mileage = 5000,
                Description = "Excellent condition, one owner"
            },
            new Vehicle
            {
                Make = "Honda",
                Model = "Civic",
                Year = 2022,
                Color = "Blue",
                Price = 22000,
                VIN = "2HGFC2F51LH123456",
                Mileage = 12000,
                Description = "Well maintained, clean title"
            },
            new Vehicle
            {
                Make = "Ford",
                Model = "F-150",
                Year = 2023,
                Color = "Red",
                Price = 35000,
                VIN = "1FTFW1ET5DFA123456",
                Mileage = 3000,
                Description = "Pickup truck, towing package included"
            }
        };

        context.Vehicles.AddRange(vehicles);

        var customers = new Customer[]
        {
            new Customer
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "john@example.com",
                Phone = "555-0101",
                Address = "123 Main St",
                City = "Springfield",
                State = "IL",
                ZipCode = "62701"
            },
            new Customer
            {
                FirstName = "Jane",
                LastName = "Doe",
                Email = "jane@example.com",
                Phone = "555-0102",
                Address = "456 Oak Ave",
                City = "Chicago",
                State = "IL",
                ZipCode = "60601"
            }
        };

        context.Customers.AddRange(customers);
        context.SaveChanges();
    }
}
