using Medicine_API.Entities;
using Medicine_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Medicine_API.DTOs;

namespace Medicine_API.Services
{
    public class CustomerService:ICustomerService
    {
        readonly ApplicationDbContext _context;
        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }   

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.AsNoTracking().ToListAsync();
        }
         public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id).AsTask();
        }
         public async Task<Customer> CreateCustomerAsync(CustomerDTO customer)
        {
            var customerEntity = new Customer
            {
                FullName = customer.Name,
                Address = customer.Address,
                Phone = customer.PhoneNumber,
                CreatedAt = customer.CreatedAt ?? DateTime.UtcNow
            };
            _context.Customers.Add(customerEntity);
            await _context.SaveChangesAsync();
            return customerEntity;
        }
         public async Task<Customer> UpdateCustomerAsync(int id, CustomerDTO customer)
        {
            var existingCustomer = await _context.Customers.FindAsync(id);
            if (existingCustomer == null)
            {
                return null;
            }
            existingCustomer.FullName = customer.Name;
            existingCustomer.Address = customer.Address;
            existingCustomer.Phone = customer.PhoneNumber;

            await _context.SaveChangesAsync();
            return existingCustomer;
        }
         public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return false;
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
