using DigitalWallet.BL;
using DigitalWallet.DA.Model;
using DigitalWallet.Database.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DigitalWallet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpGet("{PageNo}/{PageSize}")]
        public async Task<IActionResult> GetCustomers(int PageNo, int PageSize)
        {
            var lst = await _customerService.CustomerListsAsync(PageNo, PageSize);  
            return Ok(lst);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCustomerAsync(CustomerCreateRequestModel request)
        {
            var newCustomer =await _customerService.CreateCustomer(request);
            
            return Ok(newCustomer);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, CustomerUpdateRequestModel request)
        {
            if (id == 0) return NotFound("invalid id");
            var upateCustomer = await _customerService.UpdateCustomer( request);
            return Ok(upateCustomer);   
        }
    }
}
