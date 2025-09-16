using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.User;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            this._userService = userService;
        }

        [HttpPost("/register")]
        public ActionResult Register (AddUserDTO addUserDTO)
        {
            var result = _userService.Register(addUserDTO);
            return Ok(result);
        }
        [HttpPost("/login")]
        public ActionResult Login(AuthRequestDTO userRequestDto)
        {
            var result = _userService.Login(userRequestDto);
            return Ok(result);
        }
        [HttpPost("/logout")]
        public ActionResult Logout(int userId)
        {
            var result = _userService.Logout(userId);
            return Ok(result);
        }
        [HttpPost("/refreshToken")]
        public ActionResult RefreshToken(RefreshRequestDto refreshDto)
        {
            var result = _userService.RefreshToken(refreshDto);
            return Ok(result);
        }
    }
}
