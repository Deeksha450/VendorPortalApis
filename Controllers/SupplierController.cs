using IdentityService.Models.Supplier;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SupplierController(ApplicationDbContext context)
        {
            _context = context;
        }
       
        [HttpPost("basic-details")]
        public async Task<IActionResult> RegisterBasicDetails(
            [FromBody] BasicDetails request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = _context.BasicDetails
                .Any(x => x.email == request.email || x.phoneNumber == request.phoneNumber);

            if (exists)
                return Conflict("Supplier already exists");

            var supplier = new BasicDetails
            {
                firstName = request.firstName,
                phoneNumber = request.phoneNumber,
                email = request.email
            };

            _context.BasicDetails.Add(supplier);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Supplier  details saved successfully",
                supplierId = supplier.Id
            });
        }
    }
}

