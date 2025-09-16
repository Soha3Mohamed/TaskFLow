using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.User;
using TaskFLow.Models.Entities;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            this._userService = userService;
        }
       
        [HttpGet]
        public ActionResult GetUser()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _userService.GetCurrentUser(userId);
            if(!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpGet("/projectUser")]
        public ActionResult GetProjectUser(int projectId)
        {
            
            var result = _userService.GetProjectUser( projectId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }

        [HttpGet("/byEmail")]
        public ActionResult SearchUserByEmail(string email)
        {

            var result = _userService.SearchUserByEmail(email);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }

        [HttpGet("/byName")]
        public ActionResult SearchUserByName(string name)
        {
            var result = _userService.SearchUsersByName(name);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }

        [HttpPut]
        public ActionResult UpdateUser(UpdateUserDTO userDto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _userService.UpdateUser(userDto, userId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpDelete]
        public ActionResult DeleteUser()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _userService.DeleteUser(userId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpPost("/changePassword")]
        public ActionResult ChangePassword(string oldPassword, string newPassword)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _userService.ChangePassword(userId, oldPassword, newPassword);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpPost("/changeEmail")]
        public ActionResult ChangeEmail( string newEmail)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _userService.ChangeEmail(userId,newEmail);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        //[HttpPost("/resetPassword")]
        //public ActionResult ResetPassword(string email, string newPassword)
        //{
        //    var result = _userService.ResetPassword(email, newPassword);
        //    if (!result.Success)
        //    {
        //        return BadRequest(result.ErrorMessage);
        //    }
        //    return Ok(result);
        //}
        [HttpGet("/userProfile")]
        public ActionResult UserProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _userService.UserProfile(userId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
    }
}
