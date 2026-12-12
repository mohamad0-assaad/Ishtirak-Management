
using Ishtirak.Application.Models.InputModels.SubscriptionPlanInputModels;
using Ishtirak.Application.Services.SubscriptionPlanServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ishtirak.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionPlanController : ControllerBase
    {
        private readonly ISubscriptionPlanService _subscriptionPlanService;

        public SubscriptionPlanController(
            ISubscriptionPlanService subscriptionPlanService)
        {
            _subscriptionPlanService = subscriptionPlanService;
        }

        // POST: api/SubscriptionPlan
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] SubscriptionPlanCreateInputModel model,
            CancellationToken cancellationToken)
        {
            var result = await _subscriptionPlanService.CreateAsync(
                model, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ID },
                result);
        }

        // GET: api/SubscriptionPlan
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _subscriptionPlanService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/SubscriptionPlan/1
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _subscriptionPlanService.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    Message = "Subscription plan not found."
                });
            }

            return Ok(result);
        }

        // PUT: api/SubscriptionPlan/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] SubscriptionPlanUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var updated = await _subscriptionPlanService.UpdateAsync(
                id, model, cancellationToken);

            if (!updated)
            {
                return NotFound(new
                {
                    Message = "Subscription plan not found."
                });
            }

            return NoContent();
        }

        // DELETE: api/SubscriptionPlan/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            var deleted = await _subscriptionPlanService.DeleteAsync(
                id, cancellationToken);

            if (!deleted)
            {
                return NotFound(new
                {
                    Message = "Subscription plan not found."
                });
            }

            return NoContent();
        }
    }
}
