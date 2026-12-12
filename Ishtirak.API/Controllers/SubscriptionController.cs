
using Ishtirak.Application.Models.InputModels.SubscriptionInputModels;
using Ishtirak.Application.Services.SubscriptionServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ishtirak.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionController(
            ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        // POST: api/Subscription
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] SubscriptionCreateInputModel model,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _subscriptionService.CreateAsync(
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

        // GET: api/Subscription
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _subscriptionService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/Subscription/1
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _subscriptionService.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    Message = "Subscription not found."
                });
            }

            return Ok(result);
        }

        // PUT: api/Subscription/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] SubscriptionUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            try
            {
                var updated = await _subscriptionService.UpdateAsync(
                    id, model, cancellationToken);

                if (!updated)
                {
                    return NotFound(new
                    {
                        Message = "Subscription not found."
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

        // DELETE: api/Subscription/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            var deleted = await _subscriptionService.DeleteAsync(
                id, cancellationToken);

            if (!deleted)
            {
                return NotFound(new
                {
                    Message = "Subscription not found."
                });
            }

            return NoContent();
        }
    }
}
