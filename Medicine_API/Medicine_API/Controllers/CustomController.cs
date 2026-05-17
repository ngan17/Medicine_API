using Medicine_API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Medicine_API.DTOs;
namespace Medicine_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomController : ControllerBase
    {

        private readonly ICustomerService _customerService;

        public CustomController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerService.GetAllCustomersAsync();
            return Ok(customers);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCustomerAsync(CustomerDTO customer)
        {
            var resutl = await _customerService.CreateCustomerAsync(customer);
            if (resutl == null)
            {
                return BadRequest("Failed to create customer.");
            }
            ;
            return Ok(resutl);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCustomerByIdAsync(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID {id} not found.");
            }
            return Ok(customer);
        }
    } 
}
