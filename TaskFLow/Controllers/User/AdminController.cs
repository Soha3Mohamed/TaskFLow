using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFLow.Models.DTOs.Project;
using TaskFLow.Services.Implementation;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IProjectService _projectService;

        public AdminController(IUserService userService, IProjectService projectService)
        {
            this._userService = userService;
            this._projectService = projectService;
        }
        [HttpGet("/Users")]
        
        public ActionResult GetAllUsers()
        {
            var result = _userService.GetAllUsers();
            return Ok(result);
        }
        [HttpGet("/Projects")]
        public ActionResult GetAllProjects()
        {
            var result = _projectService.GetAllProjects();
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpPost]
        public ActionResult AddProject(int adminId, AddProjectDTO projectDTO)
        {
            var result = _projectService.AddProject(adminId, projectDTO);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
        [HttpPut]
        public ActionResult UpdateProject(int adminId, int projectId, AddProjectDTO projectDTO)
        {
            var result = _projectService.UpdateProject(adminId, projectId, projectDTO);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }

        [HttpDelete]
        public ActionResult DeleteProject(int projectId, int adminId)
        {
            var result = _projectService.DeleteProject(projectId, adminId);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok(result);
        }
    }
   
}
