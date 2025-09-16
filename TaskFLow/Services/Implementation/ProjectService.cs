using Microsoft.EntityFrameworkCore;
using TaskFLow.Helpers;
using TaskFLow.Models.Data;
using TaskFLow.Models.DTOs.Project;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Models.Entities;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Services.Implementation
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _dbContext;

        public ProjectService(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public ServiceResult<List<GetProjectDTO>> GetAllProjects()
        {
            var projects = _dbContext.Projects.ToList();
            if(!projects.Any() || projects.Count ==0)
            {
                return ServiceResult<List<GetProjectDTO>>.Fail("No Project Found");
            }
            var projectsDTO = projects.Select(p => new GetProjectDTO
            {
                Name = p.Name,
                Description = p.Description,
                AdminId = p.AdminId,
                Version = p.Version,
                TasksCount = p.Tasks.Count
            }).ToList();

            return ServiceResult<List<GetProjectDTO>>.Ok(projectsDTO);

        }//--------------
        public ServiceResult<List<GetProjectDTO>> GetAdminProjects(int adminId)
        {
            var user = _dbContext.Users.Include(u=>u.Projects).FirstOrDefault(u=>u.Id == adminId);
            if(user == null)
            {
                return ServiceResult<List<GetProjectDTO>>.Fail($"No Admin Was Found With This Id: {adminId}");
            }
            var userProjectsDto = user.Projects.Select(p => new GetProjectDTO
            {
                Name = p.Name,
                Description = p.Description,
                AdminId = p.AdminId,
                Version = p.Version,
                TasksCount = p.Tasks.Count
            }).ToList();
            return ServiceResult<List<GetProjectDTO>>.Ok(userProjectsDto);
        }//----------------
        public ServiceResult<List<GetProjectDTO>> GetProjectByName(string projectName)
        {
            var projects = _dbContext.Projects.Where(p=> p.Name.Contains(projectName));
            if(!projects.Any())
            {
                return ServiceResult<List<GetProjectDTO>>.Fail($"No Projects Have This Name: {projectName}");
            }
            var projectsDto = projects.Select(p => new GetProjectDTO
            {
                Name = p.Name,
                Description = p.Description,
                AdminId = p.AdminId,
                Version= p.Version,
                TasksCount = p.Tasks.Count
            }).ToList();
            return ServiceResult<List<GetProjectDTO>>.Ok(projectsDto);
        }//----------------------

        public ServiceResult<List<GetTaskDTO>> GetProjectTasks(int projectId)
        {
            var project = _dbContext.Projects.Include(p=>p.Tasks).FirstOrDefault(p=>p.Id == projectId);
            if(project == null)
            {
                return ServiceResult<List<GetTaskDTO>>.Fail($"No Project Is Found With This Name: {projectId}");
            }
            var projectTasksDto = project.Tasks.Select(t=> new GetTaskDTO
            {
                  Id = t.Id,
                  Name = t.Name,
                  Description = t.Description,
                  CreatedDate = t.CreatedDate,
                  UpdatedDate = t.UpdatedDate,
                  UserId = t.UserId,
                  CommentsCount = t.Comments.Count
            }).ToList();
            if(projectTasksDto.Count <= 0)
            {
                return ServiceResult<List<GetTaskDTO>>.Fail($"This Project Doesn't Contains Any Tasks Yet");
            }
            return ServiceResult<List<GetTaskDTO>>.Ok(projectTasksDto);
        }//------------------

        public ServiceResult<GetProjectDTO> AddProject(int adminId, AddProjectDTO projectDTO)
        {
            var userId = _dbContext.Users.Find(adminId);
            if(userId == null)
            {
                ServiceResult<GetProjectDTO>.Fail($"No Admin Was Found With This Id:{adminId}");
            }
            var project = new Project
            {
                Name = projectDTO.Name,
                Description = projectDTO.Description,
                Version = projectDTO.Version,
                AdminId = adminId,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate= DateTime.UtcNow,
            };
            _dbContext.Add(project);
            _dbContext.SaveChanges();
            var projectDto = new GetProjectDTO
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                AdminId = adminId,
                Version = project.Version,
                TasksCount = project.Tasks.Count

            };
            return ServiceResult<GetProjectDTO>.Ok(projectDto);

        }   //---------------
        public ServiceResult<GetProjectDTO> UpdateProject(int adminId, int projectId, AddProjectDTO projectDTO)
        {
            var user = _dbContext.Users.Find(adminId);
            if (user == null)
            {
                return ServiceResult<GetProjectDTO>.Fail($"No Admin Was Found With This Id: {adminId}");
            }
            var project = _dbContext.Projects.FirstOrDefault(p=>p.Id == projectId && p.AdminId == adminId); 
            if (project == null)
            {
                return ServiceResult<GetProjectDTO>.Fail($"No Project Was Found With This Id: {projectId}");
            }
            if(project.AdminId != adminId)
            {
                return ServiceResult<GetProjectDTO>.Fail($"The User: {adminId} Is Not The Admin Of The Project");
            }
            project.Name = projectDTO.Name;
            project.Description = projectDTO.Description;
            project.AdminId = adminId;
            project.Version = projectDTO.Version;

            _dbContext.SaveChanges();

            var projectDto = new GetProjectDTO
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                AdminId = adminId,
                Version = project.Version,
                TasksCount = project.Tasks.Count
            };
            return ServiceResult<GetProjectDTO>.Ok(projectDto);
        }
        public ServiceResult<bool> DeleteProject(int projectId, int adminId)
        {
            var user = _dbContext.Users.Find(adminId);
            if (user == null)
            {
                return ServiceResult<bool>.Fail($"No Admin Was Found With This Id: {adminId}");
            }
            var project = _dbContext.Projects.FirstOrDefault(p => p.Id == projectId );
            if (project == null)
            {
                return ServiceResult<bool>.Fail($"No Project Was Found With This Id: {projectId}");
            }
            if (project.AdminId != adminId)
            {
                return ServiceResult<bool>.Fail($"The User: {adminId} Is Not The Admin Of The Project");
            }
            _dbContext.Projects.Remove(project);
            _dbContext.SaveChanges();

            return ServiceResult<bool>.Ok(true);
        }

        public ServiceResult<GetProjectDTO> GetProject(int projectId)
        {
            var project = _dbContext.Projects.FirstOrDefault(p => p.Id == projectId);
            if (project == null)
            {
                return ServiceResult<GetProjectDTO>.Fail($"No Project Was Found With This Id: {projectId}");
            }
            var projectDto = new GetProjectDTO
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                AdminId = project.AdminId,
                Version = project.Version,
                TasksCount = project.Tasks.Count

            };
            return ServiceResult<GetProjectDTO>.Ok(projectDto);
        }
    }
}
