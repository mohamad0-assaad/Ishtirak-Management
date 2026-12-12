
using Ishtirak.Application.Models.InputModels.PaymentInputModels;
using Ishtirak.Application.Services.PaymentServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ishtirak.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(
            IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // POST: api/Payment
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] PaymentCreateInputModel model,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _paymentService.CreateAsync(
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

        // GET: api/Payment
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _paymentService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/Payment/1
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _paymentService.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    Message = "Payment not found."
                });
            }

            return Ok(result);
        }

        // PUT: api/Payment/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] PaymentUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            try
            {
                var updated = await _paymentService.UpdateAsync(
                    id, model, cancellationToken);

                if (!updated)
                {
                    return NotFound(new
                    {
                        Message = "Payment not found."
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

        // DELETE: api/Payment/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _paymentService.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        Message = "Payment not found."
                    });
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Message = ex.Message
                });
            }
        }
    }
}
