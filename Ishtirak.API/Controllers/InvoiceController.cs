
using Ishtirak.Application.Models.InputModels.InvoiceInputModels;
using Ishtirak.Application.Services.InvoiceServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ishtirak.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(
            IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        // POST: api/Invoice
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] InvoiceCreateInputModel model,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _invoiceService.CreateAsync(
                    model, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.ID },
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        // GET: api/Invoice
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _invoiceService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/Invoice/1
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _invoiceService.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    Message = "Invoice not found."
                });
            }

            return Ok(result);
        }

        // PUT: api/Invoice/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] InvoiceUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            try
            {
                var updated = await _invoiceService.UpdateAsync(
                    id, model, cancellationToken);

                if (!updated)
                {
                    return NotFound(new
                    {
                        Message = "Invoice not found."
                    });
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        // DELETE: api/Invoice/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _invoiceService.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        Message = "Invoice not found."
                    });
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }
    }
}
