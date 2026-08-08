using AutomobilesAPI.Data;
using AutomobilesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AutomobilesAPI.Services;

public class VehicleService : IVehicleService
{
    private readonly AutomobilesDbContext _context;

    public VehicleService(AutomobilesDbContext context)
    {
        _context = context;
    }

    public async Task<List<Vehicle>> GetAllVehiclesAsync()
    {
        return await _context.Vehicles.OrderByDescending(v => v.CreatedAt).ToListAsync();
    }

    public async Task<Vehicle?> GetVehicleByIdAsync(int id)
    {
        return await _context.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<Vehicle> CreateVehicleAsync(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }

    public async Task<Vehicle> UpdateVehicleAsync(int id, Vehicle vehicle)
    {
        var existing = await _context.Vehicles.FindAsync(id);
        if (existing == null) throw new KeyNotFoundException($"Vehicle {id} not found");

        existing.Make = vehicle.Make;
        existing.Model = vehicle.Model;
        existing.Year = vehicle.Year;
        existing.Color = vehicle.Color;
        existing.Price = vehicle.Price;
        existing.Status = vehicle.Status;
        existing.Mileage = vehicle.Mileage;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteVehicleAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null) return false;

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Vehicle>> SearchVehiclesAsync(string make, string model)
    {
        return await _context.Vehicles
            .Where(v => v.Make.Contains(make) && v.Model.Contains(model))
            .ToListAsync();
    }
}

public class CustomerService : ICustomerService
{
    private readonly AutomobilesDbContext _context;

    public CustomerService(AutomobilesDbContext context)
    {
        _context = context;
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _context.Customers.ToListAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateCustomerAsync(int id, Customer customer)
    {
        var existing = await _context.Customers.FindAsync(id);
        if (existing == null) throw new KeyNotFoundException($"Customer {id} not found");

        existing.FirstName = customer.FirstName;
        existing.LastName = customer.LastName;
        existing.Email = customer.Email;
        existing.Phone = customer.Phone;
        existing.Address = customer.Address;

        await _context.SaveChangesAsync();
        return existing;
    }
}

public class SalesService : ISalesService
{
    private readonly AutomobilesDbContext _context;

    public SalesService(AutomobilesDbContext context)
    {
        _context = context;
    }

    public async Task<List<Sale>> GetAllSalesAsync()
    {
        return await _context.Sales
            .Include(s => s.Vehicle)
            .Include(s => s.Customer)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<Sale?> GetSaleByIdAsync(int id)
    {
        return await _context.Sales
            .Include(s => s.Vehicle)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Sale> CreateSaleAsync(Sale sale)
    {
        var vehicle = await _context.Vehicles.FindAsync(sale.VehicleId);
        if (vehicle == null) throw new KeyNotFoundException($"Vehicle {sale.VehicleId} not found");

        var customer = await _context.Customers.FindAsync(sale.CustomerId);
        if (customer == null) throw new KeyNotFoundException($"Customer {sale.CustomerId} not found");

        vehicle.Status = "Sold";
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();
        return sale;
    }
}
