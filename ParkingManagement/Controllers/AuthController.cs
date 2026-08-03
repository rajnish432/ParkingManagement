using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ParkingManagement.DTO;
using ParkingManagement.Helpers;
using ParkingManagement.Services;

namespace ParkingManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly JwtServices _jwtServices;

        public AuthController(UserService userService, JwtServices jwtServices)
        {
            _userService = userService;
            _jwtServices = jwtServices;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser(UserRegisterDTO userRegisterDTO)
        {
            bool success = await _userService.Register(userRegisterDTO);

            if (!success)
                return BadRequest("Email already exists");
            return Ok("Registration successful");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Loginuser(UserLoginDTO userLoginDTO)
        {
            var user = await _userService.Login(userLoginDTO);

            if (user == null)
                return Unauthorized();
            string token = _jwtServices.GenerateToken(user);
            return Ok(new
            {
                Token = token,
                User = user.Name
            });
        }
    }
}
