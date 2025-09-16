using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            this._taskService = taskService;
        }
      
        [HttpGet("Project /{projectId}/")]
        public ActionResult GetProjectTasks(int projectId)
        {
            var result = _taskService.GetProjectTasks(projectId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpGet]
        public ActionResult GetUserTasks()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _taskService.GetUserTasks(userId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpGet("{projectId}/Task/")]
        public ActionResult GetTask(int projectId, int taskId)
        {
            var result = _taskService.GetTask(projectId, taskId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpGet("{projectId}/taskComments/")]
        public ActionResult GetTaskComments(int projectId, int taskId)
        {
            var result = _taskService.GetTaskComments(projectId, taskId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        
        [HttpPost("Project/{projectId}/")]
        public ActionResult AddTask(int projectId, AddTaskDTO taskDTO)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _taskService.AddTask(projectId, userId, taskDTO);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpPut("Project/{projectId}/")]
        public ActionResult UpdateTask(int projectId, AddTaskDTO taskDTO)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = _taskService.UpdateTask(projectId, userId, taskDTO);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpDelete("Project/{projectId}/task/")]
        public ActionResult DeleteTask(int projectId, int taskId)
        {
            var result = _taskService.DeleteTask(projectId, taskId);
            if (!result.Success)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }
    }
}
