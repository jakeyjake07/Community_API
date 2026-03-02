using Community_API.Core.Interfaces;
using Community_API.DTOs.User;
using Microsoft.AspNetCore.Mvc;

namespace Community_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var result = await _userService.Register(registerDto);

            if (result == null)
            {
                return BadRequest("Username or Email already exists");
            }

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var result = await _userService.Login(loginDto);

            if (result == null)
            {
                return Unauthorized("Invalid username or password");
            }

            return Ok(result);

        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);

        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            var result = await _userService.UpdateUser(id, updateUserDto);

            if (result == null)
            {
                return NotFound("User not found or username/email already taken");
            }


            return Ok(result);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUser(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }


    }
}
