using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.Project;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            this._projectService = projectService;
        }
        [HttpGet("/project")]
        public ActionResult GetProject(int projectId)
        {
            var result = _projectService.GetProject(projectId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpGet("/projectByName")]
        public ActionResult GetProjectByName(string projectName)
        {
            var result = _projectService.GetProjectByName(projectName);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }

        [HttpGet("/adminProjects")]
        public ActionResult GetAdminProjects(int adminId)
        {
            var result = _projectService.GetAdminProjects(adminId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }

        [HttpGet("/projectTasks")]
        public ActionResult GetProjectTasks(int projectId)
        {
            var result = _projectService.GetProjectTasks(projectId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        
    }
}
