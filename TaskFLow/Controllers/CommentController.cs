using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Claims;
using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.Comment;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            this._commentService = commentService;
        }

        [HttpGet("Task/{taskId}/")]
        public ActionResult GetComment(int taskId, int commentId)
        {
            var result = _commentService.GetComment(taskId, commentId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpGet("user/")]
        public ActionResult GetUserComments()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _commentService.GetUserComments(userId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpPost("Task/{taskId}/")]
        public ActionResult AddComment(int taskId, AddCommentDTO commentDTO)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _commentService.AddComment(taskId, userId, commentDTO);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpPut("Task/{taskId}/")]
        public ActionResult UpdateComment(int taskId,int commentId, AddCommentDTO commentDTO)
        {
            var result = _commentService.UpdateComment(taskId, commentId, commentDTO);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpDelete("Task/{taskId}/")]
        public ActionResult DeleteComment(int taskId, int commentId)
        {
            var result = _commentService.DeleteComment(taskId, commentId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
    }
}
