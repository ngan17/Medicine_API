
using Medicine_API.Entities;
using Medicine_API.DTOs;
namespace Medicine_API.Services.Interfaces
{
    public interface ICustomerService
    {
         Task<List<Customer>> GetAllCustomersAsync();
       Task<Customer> GetCustomerByIdAsync(int id);
        Task<Customer> CreateCustomerAsync(CustomerDTO customer);
        Task<Customer> UpdateCustomerAsync(int id, CustomerDTO customer);
         Task<bool> DeleteCustomerAsync(int id);
    }
}
