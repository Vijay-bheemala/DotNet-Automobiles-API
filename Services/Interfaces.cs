using AutomobilesAPI.Models;

namespace AutomobilesAPI.Services;

public interface IVehicleService
{
    Task<List<Vehicle>> GetAllVehiclesAsync();
    Task<Vehicle?> GetVehicleByIdAsync(int id);
    Task<Vehicle> CreateVehicleAsync(Vehicle vehicle);
    Task<Vehicle> UpdateVehicleAsync(int id, Vehicle vehicle);
    Task<bool> DeleteVehicleAsync(int id);
    Task<List<Vehicle>> SearchVehiclesAsync(string make, string model);
}

public interface ICustomerService
{
    Task<List<Customer>> GetAllCustomersAsync();
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<Customer> CreateCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(int id, Customer customer);
}

public interface ISalesService
{
    Task<List<Sale>> GetAllSalesAsync();
    Task<Sale?> GetSaleByIdAsync(int id);
    Task<Sale> CreateSaleAsync(Sale sale);
}
