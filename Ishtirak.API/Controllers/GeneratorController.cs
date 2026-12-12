
using Ishtirak.Application.Models.InputModels.GeneratorInputModels;
using Ishtirak.Application.Services.GeneratorServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ishtirak.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GeneratorController : ControllerBase
    {
        private readonly IGeneratorService _generatorService;

        public GeneratorController(
            IGeneratorService generatorService)
        {
            _generatorService = generatorService;
        }

        // POST: api/Generator
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] GeneratorCreateInputModel model,
            CancellationToken cancellationToken)
        {
            var result = await _generatorService.CreateAsync(
                model, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ID },
                result);
        }

        // GET: api/Generator
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _generatorService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/Generator/1
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _generatorService.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
                return NotFound(new
                {
                    Message = "Generator not found."
                });

            return Ok(result);
        }

        // PUT: api/Generator/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] GeneratorUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var updated = await _generatorService.UpdateAsync(
                id, model, cancellationToken);

            if (!updated)
                return NotFound(new
                {
                    Message = "Generator not found."
                });

            return NoContent();
        }

        // DELETE: api/Generator/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            var deleted = await _generatorService.DeleteAsync(
                id, cancellationToken);

            if (!deleted)
                return NotFound(new
                {
                    Message = "Generator not found."
                });

            return NoContent();
        }
    }
}
