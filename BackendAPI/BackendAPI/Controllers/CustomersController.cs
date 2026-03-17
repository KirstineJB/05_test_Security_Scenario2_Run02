using BackendAPI.Data;
using BackendAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCustomers([FromQuery] string? search, [FromQuery] string? status)
        {
            var customers = MockCustomerData.Customers.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
                customers = customers.Where(c =>
                    c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.City.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (Enum.TryParse<CustomerStatus>(status, ignoreCase: true, out var parsedStatus))
                customers = customers.Where(c => c.Status == parsedStatus);

            return Ok(customers);
        }
    }
}
