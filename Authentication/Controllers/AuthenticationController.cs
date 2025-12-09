using Application.Commands.User;
using Application.DTOs.User;
using MediatR;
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
    }
}
