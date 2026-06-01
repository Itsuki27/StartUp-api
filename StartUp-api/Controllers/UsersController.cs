using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StartUp_api.DTOs.Users;
using StartUp_api.Services.Interfaces;

namespace StartUp_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/users
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(new
            {
                message = "Users retrieved successfully",
                data = users
            });
        }

        // GET: api/users/1
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound(new
                {
                    message = "User not found"
                });

            return Ok(new
            {
                message = "User retrieved successfully",
                data = user
            });
        }

        // POST: api/users/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = await _userService.RegisterAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, new
            {
                message = "User registered successfully",
                data = user
            });
        }

        // POST: api/users/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _userService.LoginAsync(dto);
            return Ok(new
            {
                message = "Login successful",
                token
            });

        }

        // PUT: api/users/1
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateUserDto dto)
        {
            var user = await _userService.UpdateAsync(id, dto);
            return Ok(new
            {
                message = "User updated successfully",
                data = user
            });

        }

        // DELETE: api/users/1
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {

            var success = await _userService.DeleteAsync(id);
            return Ok(new
            {
                message = "User deleted successfully"
            });


        }

        // PUT: api/users/1/change-password
        [HttpPut("{id}/change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(int id, ChangePasswordDto dto)
        {
            var success = await _userService.ChangePasswordAsync(id, dto);
            return Ok(new
            {
                message = "Password changed successfully"
            });

        }
    }
}
