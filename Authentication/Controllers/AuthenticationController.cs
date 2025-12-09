using Application.Commands.User;
using Application.DTOs.User;
using Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(ISender sender, IConfiguration configuration) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllUser()
        {
            return Ok("Authentication Service is running.");
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
        {
            var command = new CreateUserCommand(userDto);
            var result = await sender.Send(command);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var command = new LoginCommand(login.Email, login.Password);
            var token = await sender.Send(command);

            return Ok(new { token });
        }

        [Authorize(Roles = "admin")]
        [HttpGet("user-details")]
        public async Task<ViewUserDto?> GetUserByIdAsync(int userId)
        {
            var command = new GetUserByIdQuery(userId);
            var user = await sender.Send(command);
            return user;
        }
    }
}
