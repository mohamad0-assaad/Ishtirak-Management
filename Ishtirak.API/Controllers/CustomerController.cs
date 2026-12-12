
using Ishtirak.Application.Models.InputModels.CustomerInputModels;
using Ishtirak.Application.Services.CustomerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ishtirak.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(
            ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // POST: api/Customer
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CustomerCreateInputModel model,
            CancellationToken cancellationToken)
        {
            var result = await _customerService.CreateAsync(
                model, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ID },
                result);
        }

        // GET: api/Customer
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _customerService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/Customer/1
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _customerService.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
                return NotFound(new
                {
                    Message = "Customer not found."
                });

            return Ok(result);
        }

        // PUT: api/Customer/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] CustomerUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var updated = await _customerService.UpdateAsync(
                id, model, cancellationToken);

            if (!updated)
                return NotFound(new
                {
                    Message = "Customer not found."
                });

            return NoContent();
        }

        // DELETE: api/Customer/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            var deleted = await _customerService.DeleteAsync(
                id, cancellationToken);

            if (!deleted)
                return NotFound(new
                {
                    Message = "Customer not found."
                });

            return NoContent();
        }
    }
}
