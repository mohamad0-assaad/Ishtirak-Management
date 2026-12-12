
using Ishtirak.Application.Models.InputModels.UserInputModels;
using Ishtirak.Application.Services.UserServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ishtirak.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] UserLoginInputModel model,
            CancellationToken cancellationToken)
        {
            var result = await _userService.Login(
                model, cancellationToken);

            if (result == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid email or password."
                });
            }

            return Ok(result);
        }

        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirst("UserID")?.Value;
            var email = User.FindFirst("UserEmail")?.Value;

            return Ok(new
            {
                UserId = userId,
                Email = email
            });
        }


        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register(
            [FromBody] UserRegisterInputModel model,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _userService.Register(
                    model, cancellationToken);

                return StatusCode(
                    StatusCodes.Status201Created, result);
            }
            catch (InvalidOperationException ex)
                when (ex.Message == "Email already exists.")
            {
                return Conflict(new
                {
                    Message = ex.Message
                });
            }
        }


        [HttpGet("admin-only")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            return Ok(new
            {
                Message = "Welcome Admin!"
            });
        }
    }
}
